using Puns.Semantics;
using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
namespace Puns.Eval.ExpressionEval.LetsTryThisShitAgain
{

    class KonnichiwaLocal
    {
        private readonly object[] _parameters;
        private readonly PunSyntax _pun;
        private readonly TypeInference _typeInference;
        private readonly Dictionary<string, ParameterExpression> _variables = new();
        private const string Random = "$$$ random $$$";

        public KonnichiwaLocal(PunSyntax pun, Semantics.TypeInference typeInference, params object[] parameters)
        {
            _parameters = parameters;
            _pun = pun;
            _typeInference = typeInference;
        }

        public Action Tell()
        {
            for (int i = 0; i < _parameters.Length; i++)
            {
                var variable = Expression.Variable(typeof(object), $"param{i}");
                _variables.Add($"param{i}", variable);
            }
            _variables.Add(Random, Expression.Variable(typeof(System.Random), Random));

            var initParameters =
                _parameters.Select((param, i) =>
                    Expression.Assign(
                        _variables[$"param{i}"],
                        Cast<object>(Expression.Constant(param))
                        )
                ).ToList();

            var initRandom =
                Expression.Assign(
                    _variables[Random],
                    Expression.New(typeof(Random))
                    );

            var variables =
                _typeInference
                .Variables()
                .Select(v => Expression.Variable(v.Item2, v.Item1))
                .ToList();

            variables.ForEach(v => _variables.Add(v.Name, v));

            var stmts =
                Expression.Block(
                    _variables.Values.ToArray(),
                    initParameters
                    .Append(initRandom)
                    .Concat(_pun.Statements.Select(RunStatementBase))
                    );

            var main = Expression.Lambda<Action>(stmts);

            var code = main.Compile();

            return code;
        }

        public Action TellMethod() => Tell();/*
        {
            var parameters =
                Expression.NewArrayInit(typeof(object), _parameters.Select(p => Expression.TypeAs(Expression.Constant(p), typeof(object))).ToList());

            var createEvalState =
                Expression.Call(
                    GetMethodInfo(() => KonnichiwaEmbedding.CreateEvalState(null)),
                    parameters
                    );

            _evalState = Expression.Variable(typeof(OptimizedClosure.EvalState));

            var stmts =
                Expression.Block(
                    new[] { _evalState },
                    _pun.Statements.Select(RunStatementBase)
                    .Prepend(Expression.Assign(_evalState, createEvalState))
                    );

            var main = Expression.Lambda<Action>(stmts);

            var asmName = new AssemblyName($"{typeof(Konnichiwa).Name}asm{main.GetHashCode()}");
            var typeName = $"{typeof(Konnichiwa).Name}{main.GetHashCode()}";
            var asmBuilder = AssemblyBuilder.DefineDynamicAssembly(asmName, AssemblyBuilderAccess.Run);
            var moduleBuilder = asmBuilder.DefineDynamicModule(typeName);
            var typeBuilder = moduleBuilder.DefineType(typeName, TypeAttributes.Public);
            var methodBuilder = typeBuilder.DefineMethod("Run", MethodAttributes.Static, typeof(void), Array.Empty<Type>());
            Expression.Lambda<Action>(main).CompileToMethod(methodBuilder);
            var createdType = typeBuilder.CreateType();

            var mi = createdType.GetMethods(BindingFlags.NonPublic | BindingFlags.Static)[1];
            var func = Delegate.CreateDelegate(typeof(Action), mi);
            return (Action)func;
        }
        */
        private Expression RunStatementBase(StatementSyntax statement) =>
            statement switch
            {
                ForStatementSyntax forStatement =>
                    RunStatement(forStatement),
                WhileStatementSyntax whileStatement =>
                    RunStatement(whileStatement),
                BlockStatementSyntax blockStatement =>
                    RunStatement(blockStatement),
                IfStatementSyntax ifStatement =>
                    RunStatement(ifStatement),
                NothingStatementSyntax nop =>
                    RunStatement(nop),
                WriteStatementSyntax writeStatement =>
                    RunStatement(writeStatement),
                WriteLineStatementSyntax writeLineStatement =>
                    RunStatement(writeLineStatement),
                LetStatementSyntax letStatement =>
                    RunStatement(letStatement),
                _ =>
                    throw new Exception("Unknown statement")
            };

        private Expression RunStatement(ForStatementSyntax forStatementSyntax)
        {
            var start = Expression.Variable(typeof(int));
            var end = Expression.Variable(typeof(int));

            var loopEnd = Expression.Label();

            var assignStartVariable = Expression.Assign(start, CalculateExpression<int>(forStatementSyntax.StartExpression));

            var assignEndVariable = Expression.Assign(end, CalculateExpression<int>(forStatementSyntax.EndExpression));

            var loopVariableName = forStatementSyntax.LoopVariableIdentifier.Text.ToLower();

            var loopVariable = _variables[loopVariableName];
            var updateLoopVariable =
                Expression.Assign(loopVariable, Cast(loopVariable.Type, start));

            var loopBody =
                Expression.Block(
                    updateLoopVariable,
                    RunStatementBase(forStatementSyntax.LoopBodyStatement),
                    Expression.Increment(start)
                    );
            return
                Expression.Block(
                    new[] { start, end },
                    assignStartVariable,
                    assignEndVariable,
                    Expression.Loop(
                        Expression.IfThenElse(
                            Expression.LessThanOrEqual(start, end),
                            loopBody,
                            Expression.Break(loopEnd)
                            )
                        )
                    );
        }

        private Expression RunStatement(WhileStatementSyntax whileStatementSyntax)
        {
            var end = Expression.Label();

            var loopCondition = Expression.IsTrue(CalculateExpression<bool>(whileStatementSyntax.ConditionExpression));

            var body =
                Expression.IfThenElse(
                    loopCondition,
                    RunStatementBase(whileStatementSyntax.LoopBodyStatement),
                    Expression.Break(end)
                    );

            return Expression.Loop(
                body,
                end
                );
        }

        private Expression RunStatement(IfStatementSyntax ifStatementSyntax)
        {
            if (ifStatementSyntax.ElseOptionStatement is ElseOptionSyntax elseOptionSytax)
            {
                return Expression.IfThenElse(
                    CalculateExpression<bool>(ifStatementSyntax.ConditionExpression),
                    RunStatementBase(ifStatementSyntax.SuccessBranchStatement),
                    RunStatementElse(elseOptionSytax)
                    );
            }
            else
            {
                return Expression.IfThen(
                    CalculateExpression<bool>(ifStatementSyntax.ConditionExpression),
                    RunStatementBase(ifStatementSyntax.SuccessBranchStatement)
                    );
            }
        }

        private Expression RunStatementElse(ElseOptionSyntax elseOptionSyntax) =>
            elseOptionSyntax switch
            {
                ElseStatementSyntax elseStatementSyntax => RunStatementBase(elseStatementSyntax.SuccessBranchStatement),
                ElseIfStatementSyntax elseIfStatementSyntax =>
                    elseIfStatementSyntax.ElseOptionSyntax is ElseOptionSyntax innerElseOptionSyntax
                        ? Expression.IfThenElse(
                            CalculateExpression<bool>(elseIfStatementSyntax.ConditionExpression),
                            RunStatementBase(elseIfStatementSyntax.SuccessBranchStatement),
                            RunStatementElse(innerElseOptionSyntax)
                            )
                        : Expression.IfThen(
                            CalculateExpression<bool>(elseIfStatementSyntax.ConditionExpression),
                            RunStatementBase(elseIfStatementSyntax.SuccessBranchStatement)
                            )
            };


        private Expression RunStatement(NothingStatementSyntax nothingStatementSyntax)
        {
            var label = Expression.Label();
            return Expression.Label(label);
        }

        private Expression RunStatement(BlockStatementSyntax blockStatementSyntax) =>
            blockStatementSyntax.Body.Select(RunStatementBase) is var body && body.Any()
                ? Expression.Block(body)
                : Expression.Label(Expression.Label());

        private Expression RunStatement(LetStatementSyntax letStatementSyntax)
        {
            var variableName = letStatementSyntax.IdentifierToken.Text.ToLower();
            var result = CalculateExpression(letStatementSyntax.Expression);

            var variable = _variables[variableName];

            return Expression.Assign(
                variable,
                Cast(variable.Type, result)
                );
        }

        private Expression RunStatement(WriteLineStatementSyntax writeLineStatementSyntax)
        {
            var param = CalculateExpression(writeLineStatementSyntax.Expression);

            var writeLineMethod = typeof(KonnichiwaEmbedding).GetMethod("WriteLine", new[] { param.Type });

            return Expression.Call(writeLineMethod, param);
        }

        private Expression RunStatement(WriteStatementSyntax writeStatementSyntax)
        {
            var expression = CalculateExpression(writeStatementSyntax.Expression);

            return Expression.Call(
                typeof(KonnichiwaEmbedding).GetMethod("Write", new[] { expression.Type })!,
                expression
                );
        }

        private Expression Cast<T>(Expression result) => Cast(typeof(T), result);

        private Expression Cast (Type toType, Expression result)
        {
            if (toType == typeof(object))
            {
                return Expression.TypeAs(result, typeof(object));
            }
            else
            {
                if (toType == result.Type)
                {
                    return result;
                }
                else
                {
                    var typeError =
                        typeof(KonnichiwaEmbedding)
                        .GetMethod(nameof(KonnichiwaEmbedding.TypeError))
                        !.MakeGenericMethod(toType);

                    var resultObject = Expression.Variable(typeof(object));
                    var resultLabel = Expression.Label(toType);


                    return
                        Expression.Block(
                            new[] { resultObject },
                            Expression.Assign(resultObject, Expression.TypeAs(result, typeof(object))),
                            Expression.Return(
                                resultLabel,
                                Expression.Condition(
                                    Expression.TypeIs(resultObject, toType),
                                    Expression.Convert(resultObject, toType),
                                    Expression.Call(typeError, resultObject)
                                    )
                                ),
                            Expression.Label(resultLabel, Expression.Default(toType))
                            );
                }
            }
        }

        private Expression CalculateExpression(ExpressionSyntax exp) =>
             exp switch
             {
                 LiteralExpressionSyntax literal => CalculateExpression(literal),
                 IdentifierExpressionSyntax identifier => CalculateExpression(identifier),
                 BracketExpressionSyntax bracketExpression => CalculateExpression(bracketExpression),
                 UnaryExpressionSyntax unaryExpression => CalculateExpression(unaryExpression),
                 BinaryExpressionSyntax binaryExpression => CalculateExpression(binaryExpression),
                 ReadIntExpressionSyntax readIntExpression => CalculateExpression(readIntExpression),
                 ReadLineExpressionSyntax readStringExpression => CalculateExpression(readStringExpression),
                 ReadBoolExpressionSyntax readBoolExpression => CalculateExpression(readBoolExpression),
                 RandomExpressionToken randomExpression => CalculateExpression(randomExpression),
                 _ => throw new Exception("Unknown exception")
             };

        private Expression CalculateExpression<T>(ExpressionSyntax exp) => Cast<T>(CalculateExpression(exp));

        private Expression CalculateExpression(RandomExpressionToken randomExpressionToken) =>
            Expression.Call(
                _variables[Random],
                typeof(Random).GetMethod("Next", new[] { typeof(int) })!,
                CalculateExpression<int>(randomExpressionToken.CeilingExpression)
                );

        private Expression CalculateExpression(ReadBoolExpressionSyntax readBoolExpressionSyntax)
        {
            Expression<Func<bool>> func = () => KonnichiwaEmbedding.ReadBool();

            return func.Body;
        }

        private Expression CalculateExpression(ReadIntExpressionSyntax readIntExpressionSyntax)
        {
            Expression<Func<int>> func = () => KonnichiwaEmbedding.ReadInt();

            return func.Body;
        }

        private Expression CalculateExpression(BinaryExpressionSyntax binaryExpressionSyntax)
        {
            return binaryExpressionSyntax.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.AddKeywordToken => IntegerParameterExpression(Expression.Add),
                PunSyntaxKind.SubKeywordToken => IntegerParameterExpression(Expression.Subtract),
                PunSyntaxKind.MulKeywordToken => IntegerParameterExpression(Expression.Multiply),
                PunSyntaxKind.DivKeywordToken => IntegerParameterExpression(Expression.Divide),
                PunSyntaxKind.ModKeywordToken => IntegerParameterExpression(Expression.Modulo),
                PunSyntaxKind.GtKeywordToken => IntegerParameterExpression(Expression.GreaterThan),
                PunSyntaxKind.GteKeywordToken => IntegerParameterExpression(Expression.GreaterThanOrEqual),
                PunSyntaxKind.LtKeywordToken => IntegerParameterExpression(Expression.LessThan),
                PunSyntaxKind.LteKeywordToken => IntegerParameterExpression(Expression.LessThanOrEqual),

                PunSyntaxKind.AndKeywordToken => BooleanParameterExpression(Expression.AndAlso),
                PunSyntaxKind.OrKeywordToken => BooleanParameterExpression(Expression.OrElse),
                PunSyntaxKind.XorKeywordToken => BooleanParameterExpression(Expression.ExclusiveOr),

                PunSyntaxKind.ConKeywordToken => ConcatExpression(),
                PunSyntaxKind.EqKeywordToken => EqualsParameterExpression(),
                PunSyntaxKind.NqKeywordToken => Expression.Not(EqualsParameterExpression()),

                var otherBinaryOperator => throw new Exception($"Unkown binary operator {otherBinaryOperator}")
            };

            BinaryExpression IntegerParameterExpression(Func<Expression, Expression, BinaryExpression> operatorExpression) =>
                operatorExpression(
                    CalculateExpression<int>(binaryExpressionSyntax.FirstParameterExpression),
                    CalculateExpression<int>(binaryExpressionSyntax.SecondParameterExpression)
                    );

            BinaryExpression BooleanParameterExpression(Func<Expression, Expression, BinaryExpression> operatorExpression) =>
                operatorExpression(
                    CalculateExpression<bool>(binaryExpressionSyntax.FirstParameterExpression),
                    CalculateExpression<bool>(binaryExpressionSyntax.SecondParameterExpression)
                    );

            Expression EqualsParameterExpression()
            {
                var first = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression);
                var second = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression);

                if (first.Type == typeof(object) && second.Type == typeof(object))
                {
                    return Expression.Call(
                        GetMethodInfo(() => KonnichiwaEmbedding.IsEqual(new object(), new object())),
                        first,
                        second
                        );
                }
                else if (first.Type == typeof(object))
                {
                    return Expression.Equal(
                        Cast(second.Type, first),
                        second
                        );
                }
                else if (second.Type == typeof(object))
                {
                    return Expression.Equal(
                        first,
                        Cast(first.Type, second)
                        );
                }
                else if(second.Type != first.Type)
                {
                    throw new Exception("Comparing values of different types.");
                }
                else
                {
                    return Expression.Equal(first, second);
                }
            }

            Expression ConcatExpression()
            {
                var first = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression);
                var second = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression);

                if (first.Type != typeof(string))
                {
                    var toString =
                        typeof(KonnichiwaEmbedding)
                        .GetMethod(nameof(KonnichiwaEmbedding.ToString), new[] { first.Type })!;

                    first = Expression.Call(toString, first);
                }

                if (second.Type != typeof(string))
                {
                    var toString =
                        typeof(KonnichiwaEmbedding)
                        .GetMethod(nameof(KonnichiwaEmbedding.ToString), new[] { second.Type })!;

                    second = Expression.Call(toString, second);
                }

                return Expression.Call(
                    GetMethodInfo(() => KonnichiwaEmbedding.Concat("", "")),
                    first,
                    second
                    );
            }
        }

        private Expression CalculateExpression(UnaryExpressionSyntax unaryExpressionSyntax)
        {
            if (unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind == PunSyntaxKind.NotKeywordToken)
            {
                return Expression.Not(CalculateExpression<bool>(unaryExpressionSyntax.ParameterExpression));
            }
            else
            {
                throw new Exception($"Unknown unary operator {unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind}");
            }
        }

        private Expression CalculateExpression(BracketExpressionSyntax bracketExpressionSyntax) =>
            CalculateExpression(bracketExpressionSyntax.InnerExpression);

        private Expression CalculateExpression(IdentifierExpressionSyntax identifierExpressionSyntax) =>
            _variables[identifierExpressionSyntax.IdentifierToken.Text.ToLower()];

        private Expression CalculateExpression(LiteralExpressionSyntax literalExpressionSyntax) => Expression.Constant(literalExpressionSyntax.literalToken.Value);

        private Expression CalculateExpression(ReadLineExpressionSyntax readLineExpressionSyntax)
        {
            Expression<Func<string>> func = () => Console.ReadLine();

            return func.Body;
        }

        private MethodInfo GetMethodInfo(Expression<Action> action) =>
            ((MethodCallExpression)action.Body).Method;

        private MethodInfo GetMethodInfo<T>(Expression<Func<T>> func) =>
            ((MethodCallExpression)func.Body).Method;

        private MethodInfo ChooseMethod(Type t, Expression<Action> whenInt, Expression<Action> whenBool, Expression<Action> whenString, Expression<Action> whenDefault)
        {
            if (t == typeof(int))
            {
                return GetMethodInfo(whenInt);
            }
            else if (t == typeof(bool))
            {
                return GetMethodInfo(whenBool);
            }
            else if (t == typeof(string))
            {
                return GetMethodInfo(whenString);
            }
            else
            {
                return GetMethodInfo(whenDefault);
            }
        }

        private MethodInfo ChooseFunction(Type t, Expression<Func<int>> whenInt, Expression<Func<bool>> whenBool, Expression<Func<string>> whenString, Expression<Func<object>> whenDefault)
        {
            if (t == typeof(int))
            {
                return GetMethodInfo(whenInt);
            }
            else if (t == typeof(bool))
            {
                return GetMethodInfo(whenBool);
            }
            else if (t == typeof(string))
            {
                return GetMethodInfo(whenString);
            }
            else
            {
                return GetMethodInfo(whenDefault);
            }
        }
        
        private MethodInfo SetVariable(Type variableType) =>
            ChooseMethod(
                variableType,
                () => KonnichiwaEmbedding.SetIntVariable(null, string.Empty, 0),
                () => KonnichiwaEmbedding.SetBoolVariable(null, string.Empty, false),
                () => KonnichiwaEmbedding.SetStringVariable(null, string.Empty, ""),
                () => KonnichiwaEmbedding.SetVariable(null, string.Empty, new object())
                );
    }
}
