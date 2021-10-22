using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
/*
namespace Puns.Eval
{
    
    class PunEvalExpression
    {
        readonly object[] _parameters;
        readonly PunSyntax _pun;
        EvalState _state;

        class EvalState
        {
            public Dictionary<string, object?> Variables { get; } = new Dictionary<string, object?>();
            public Random Random { get; } = new Random();

            public EvalState(object[] parameters)
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    object parameter = parameters[i];
                    if (parameter is int || parameter is bool || parameter is string)
                    {
                        Variables.Add($"param{i}", parameters[i]);
                    }
                    else
                    {
                        throw new Exception($"Pun parameters can only be int, bool or string. Type was {parameter?.GetType()?.Name ?? "null"}.");
                    }
                }
            }

            public object? GetVariable(string variableName)
            {
                if (Variables.TryGetValue(variableName.ToLower(), out object? value))
                {
                    return value;
                }
                else return null;
            }

            public void SetVariable(string variableName, object value)
            {
                Variables[variableName.ToLower()] = value;
            }

            public void RemoveVariable(string variableName)
            {
                Variables.Remove(variableName.ToLower());
            }
        }

        class UNIT { }

        private static UNIT Unit { get; } = new UNIT();

        public PunEvalExpression(PunSyntax pun, params object[] parameters)
        {
            _parameters = parameters;
            _pun = pun;
        }

        public Action Tell()
        {
            var state = new EvalState(_parameters);

            var stmts = _pun.Statements.Select(RunStatement).ToArray();

            return () =>
            {
                foreach (var stmt in stmts)
                {
                    stmt(state);
                }
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(StatementSyntax stmt)
        {
            return stmt switch
            {
                ForStatementSyntax forStatement =>
                    RunStatement(forStatement),
                WhileStatementSyntax whileStatement =>
                    RunStatement(whileStatement),
                BlockStatementSyntax blockStatement =>
                    RunStatement(blockStatement),
                IfStatementSyntax ifStatement =>
                    RunStatement(ifStatement),
                ElseStatementSyntax elseStatementSyntax =>
                    RunStatement(elseStatementSyntax),
                ElseIfStatementSyntax elseIfStatement =>
                    RunStatement(elseIfStatement),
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
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(ElseOptionSyntax stmt) => RunStatement((dynamic)stmt);

        private Expression<Func<EvalState, UNIT>> RunStatement(ForStatementSyntax forStatement)
        {
            var currentValueExpression = CalculateExpression<int>(forStatement.StartExpression);
            var upperBoundExpression = CalculateExpression<int>(forStatement.EndExpression);
            string identifier = forStatement.LoopVariableIdentifier.Text;
            var loopBodyStatement = RunStatement(forStatement.LoopBodyStatement);

            return state =>
            {
                if (state.GetVariable(identifier) is object)
                {
                    throw new Exception($"Variable '{identifier}' is already taken.");
                }
                int currentValue = currentValueExpression(state);
                int upperBound = upperBoundExpression(state);
                while (currentValue <= upperBound)
                {
                    state.SetVariable(identifier, currentValue);
                    RunStatement(forStatement.LoopBodyStatement);
                    ++currentValue;
                }
                state.RemoveVariable(identifier);
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(WhileStatementSyntax whileStatement)
        {
            var condition = CalculateExpression<bool>(whileStatement.ConditionExpression);
            var body = RunStatement(whileStatement.LoopBodyStatement);

            return state =>
            {
                while (condition(state))
                {
                    body(state);
                }
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(BlockStatementSyntax blockStatement)
        {
            var body = blockStatement.Body.Select(RunStatement).ToArray();

            return state =>
            {
                foreach (var stmt in body)
                {
                    stmt(state);
                }
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(IfStatementSyntax ifStatement)
        {
            var condition = CalculateExpression<bool>(ifStatement.ConditionExpression);
            var successBranch = RunStatement(ifStatement.SuccessBranchStatement);
            Expression<Func<EvalState, UNIT>> elseBranch =
                ifStatement.ElseOptionStatement is ElseOptionSyntax elseOption
                    ? RunStatement(elseOption)
                    : _ => { };

            return state =>
            {
                if (condition(state))
                {
                    successBranch(state);
                }
                else
                {
                    elseBranch(state);
                }
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(ElseStatementSyntax elseStatement)
        {
            // if we got here we know we have to execute it
            return RunStatement(elseStatement.SuccessBranchStatement);
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(ElseIfStatementSyntax elseIfStatement)
        {
            var condition = CalculateExpression<bool>(elseIfStatement.ConditionExpression);
            var successBranch = RunStatement(elseIfStatement.SuccessBranchStatement);
            Expression<Func<EvalState, UNIT>> elseBranch =
                elseIfStatement.ElseOptionSyntax is ElseOptionSyntax elseOption
                    ? RunStatement(elseOption)
                    : _ => { };

            return state =>
            {
                if (condition(state))
                {
                    successBranch(state);
                }
                else
                {
                    elseBranch(state);
                }
            };
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(NothingStatementSyntax _) => _state =>
        {
            // ;)
        };

        private Expression<Func<EvalState, UNIT>> RunStatement(WriteStatementSyntax writeStatement)
        {
            var parameter = CalculateExpression<object>(writeStatement.Expression);

            return state =>
                System.Console.Write(
                    parameter(state) switch
                    {
                        int i => i.ToString(),
                        true => "true",
                        false => "false",
                        string s => s,
                        _ => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                    }
                );
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(WriteLineStatementSyntax writeLineStatement)
        {
            var parameter = CalculateExpression<object>(writeLineStatement.Expression);

            return state =>
                System.Console.WriteLine(
                    parameter(state) switch
                    {
                        int i => i.ToString(),
                        true => "true",
                        false => "false",
                        string s => s,
                        _ => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                    }
                );
        }

        private Expression<Func<EvalState, UNIT>> RunStatement(LetStatementSyntax letStatement)
        {
            var identifier = letStatement.IdentifierToken.Text;
            var value = CalculateExpression<object>(letStatement.Expression);

            return state => state.SetVariable(identifier, value(state));
        }

        private Expression CalculateExpression<T>(ExpressionSyntax exp)
        {
            Expression result =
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
                }; ;

            var typeTest = Expression.TypeAs(result, typeof(T));

            var returnLabel = Expression.Label(typeof(T));

            var ifType = Expression.

            return Expression.Type
            {
                if (result(state) is T r)
                {
                    return r;
                }
                else
                {
                    throw new Exception($"Expected {typeof(T)}, but actual expression was {result?.GetType()?.Name ?? "null"}");
                }
            };
        }

        private static object Throw(string text) => throw new Exception(text);

        private Expression<Func<EvalState, object>> CalculateExpression(LiteralExpressionSyntax literal) => _state =>
            literal.literalToken.Value!;

        private Expression<Func<EvalState, object>> CalculateExpression(IdentifierExpressionSyntax identifier) => state =>
            state.GetVariable(identifier.IdentifierToken.Text)
                ?? Throw($"Nem emlékszem hogy mondtad volna már, hogy '{identifier.IdentifierToken.Text}'");

        private Expression<Func<EvalState, object>> CalculateExpression(BracketExpressionSyntax bracketExpression) => state =>
            CalculateExpression<object>(bracketExpression.InnerExpression)(state);

        private Expression<Func<EvalState, object>> CalculateExpression(UnaryExpressionSyntax unaryExpression)
        {
            var parameter = CalculateExpression<bool>(unaryExpression.ParameterExpression);

            return state => X(state);
        }

        object X(EvalState state) => unaryExpression.UnaryOperatorToken.SyntaxKind switch
        {
            PunSyntaxKind.NotKeywordToken => !parameter(state),
            var other => throw new Exception($"Unknown unary operator {other}")
        };

        private Expression<Func<EvalState, object>> CalculateExpression(BinaryExpressionSyntax binaryExpression)
        {
            //Func<EvalState, T> Eval<T>(ExpressionSyntax e) => CalculateExpression<T>(e);

            var left = CalculateExpression<object>(binaryExpression.FirstParameterExpression);
            var right = CalculateExpression<object>(binaryExpression.SecondParameterExpression);


            return state => binaryExpression.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.EqKeywordToken => (object)(
                    Eval<object>(state, left) is object x1 &&
                    Eval<object>(state, right) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )
                    ),
                PunSyntaxKind.NqKeywordToken => (object)(
                    Eval<object>(state, left) is object x1 &&
                    Eval<object>(state, right) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? !x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )
                    ),
                PunSyntaxKind.OrKeywordToken => Eval<bool>(state, left) || Eval<bool>(state, right),
                PunSyntaxKind.AndKeywordToken => Eval<bool>(state, left) && Eval<bool>(state, right),
                PunSyntaxKind.XorKeywordToken => Eval<bool>(state, left) ^ Eval<bool>(state, right),

                PunSyntaxKind.AddKeywordToken => Eval<int>(state, left) + Eval<int>(state, right),
                PunSyntaxKind.SubKeywordToken => Eval<int>(state, left) - Eval<int>(state, right),
                PunSyntaxKind.MulKeywordToken => Eval<int>(state, left) * Eval<int>(state, right),
                PunSyntaxKind.DivKeywordToken => Eval<int>(state, left) / Eval<int>(state, right),
                PunSyntaxKind.ModKeywordToken => Eval<int>(state, left) % Eval<int>(state, right),

                PunSyntaxKind.ConKeywordToken => $"{Eval<object>(state, left)}{Eval<object>(state, right)}",

                PunSyntaxKind.LtKeywordToken => Eval<int>(state, left) < Eval<int>(state, right),
                PunSyntaxKind.LteKeywordToken => Eval<int>(state, left) <= Eval<int>(state, right),
                PunSyntaxKind.GtKeywordToken => Eval<int>(state, left) > Eval<int>(state, right),
                PunSyntaxKind.GteKeywordToken => Eval<int>(state, left) >= Eval<int>(state, right),
                _ => throw new Exception($"Unkown binary operator {binaryExpression.BinaryOperatorToken.SyntaxKind}")
            };

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static T Eval<T>(EvalState state, Expression<Func<EvalState, object>> exp) =>
                exp(state) is var result && result is T t
                    ? t
                    : throw new Exception($"Expected {typeof(T)}, but actual expression was {result?.GetType()?.Name ?? "null"}");
        }

        private Expression<Func<EvalState, object>> CalculateExpression(ReadIntExpressionSyntax readIntExpression) => _state =>
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        };

        private Expression<Func<EvalState, object>> CalculateExpression(ReadLineExpressionSyntax readStringExpression) => _state =>
        {
            return Console.ReadLine();
        };

        private Expression<Func<EvalState, object>> CalculateExpression(ReadBoolExpressionSyntax readBoolExpression) => _state =>
        {
            string line = System.Console.ReadLine();
            List<string> trues = new() { "true", "t", "yes", "y", "igaz", "i" };
            List<string> falses = new() { "false", "f", "no", "n", "hamis", "h" };
            while (true)
            {
                if (trues.Contains(line.ToLower()))
                {
                    return true;
                }
                else if (falses.Contains(line.ToLower()))
                {
                    return false;
                }
                else
                {
                    System.Console.WriteLine("Nem sikerült igaz/hamis értéket beolvasni, próbáld újra.");
                    line = System.Console.ReadLine();
                }
            }
        };

        private Expression<Func<object>> CalculateExpression(RandomExpressionToken randomExpression)
        {
            var ceiling = CalculateExpression<int>(randomExpression.CeilingExpression);

            return state => state.Random.Next(ceiling(state));
        }
    }
}
*/