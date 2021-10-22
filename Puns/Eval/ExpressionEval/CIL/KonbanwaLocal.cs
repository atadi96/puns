using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

using Generator = System.Action<System.Reflection.Emit.ILGenerator>;

namespace Puns.Eval.ExpressionEval.CIL
{
    class KonbanwaLocal
    {
        readonly object[] _parameters;
        readonly PunSyntax _pun;
        private readonly Semantics.TypeInference _typeInference;
        private readonly Dictionary<string, LocalBuilder> _variables = new();
        private LocalBuilder _random;

        public KonbanwaLocal(PunSyntax pun, Semantics.TypeInference typeInference, params object[] parameters)
        {
            _parameters = parameters;
            _pun = pun;
            _typeInference = typeInference;
        }

        public Action TellMethod()
        {
            Generator stmts =
                ilGenerator =>
                {
                    foreach (var stmt in _pun.Statements)
                    {
                        RunStatementBase(stmt)(ilGenerator);
                    }
                    ilGenerator.Emit(OpCodes.Ret);
                };

            Generator init =
                ilGenerator =>
                {
                    for (int i = 0; i < _parameters.Length; i++)
                    {
                        var name = $"param{i}";
                        var paramVariable = ilGenerator.DeclareLocal(typeof(object));
                        _variables.Add(name, paramVariable);

                        var paramValue =
                            new ExpressionGenerator(
                                valGenerator =>
                                {
                                    switch (_parameters[i])
                                    {
                                        case int i:
                                            valGenerator.Emit(OpCodes.Ldc_I4, i);
                                            break;
                                        case true:
                                            valGenerator.Emit(OpCodes.Ldc_I4_1);
                                            break;
                                        case false:
                                            valGenerator.Emit(OpCodes.Ldc_I4_0);
                                            break;
                                        case string s:
                                            valGenerator.Emit(OpCodes.Ldstr, s);
                                            break;
                                        default:
                                            break;
                                    }
                                },
                                _parameters[i].GetType()
                                );

                        Cast(typeof(object), paramValue)
                            .Generator(ilGenerator);
                        ilGenerator.Emit(OpCodes.Stloc, paramVariable);
                    }

                    _random = ilGenerator.DeclareLocal(typeof(Random));
                    ilGenerator.Emit(OpCodes.Newobj, typeof(Random).GetConstructor(Array.Empty<Type>())!);
                    ilGenerator.Emit(OpCodes.Stloc, _random);

                    foreach ((var varName, var varType) in _typeInference.Variables())
                    {
                        var local = ilGenerator.DeclareLocal(varType);
                        _variables[varName] = local;
                    }
                };

            var hashCode = new Random().Next();
            var asmName = new AssemblyName($"{typeof(Konbanwa).Name}asm{hashCode}");
            var typeName = $"{typeof(Konbanwa).Name}{hashCode}";
            var asmBuilder = AssemblyBuilder.DefineDynamicAssembly(asmName, AssemblyBuilderAccess.Run);
            var moduleBuilder = asmBuilder.DefineDynamicModule(typeName);
            var typeBuilder = moduleBuilder.DefineType(typeName, TypeAttributes.Public);
            var methodBuilder = typeBuilder.DefineMethod("Run", MethodAttributes.Static, typeof(void), new [] { typeof(object[]) });

            var ilGenerator = methodBuilder.GetILGenerator();

            init(ilGenerator);
            stmts(ilGenerator);

            var createdType = typeBuilder.CreateType();

            new Lokad.ILPack.AssemblyGenerator().GenerateAssembly(asmBuilder, "C:\\Users\\abonyi\\Desktop\\testasm.dll");

            var runMethodInfo = createdType.GetMethods(BindingFlags.NonPublic | BindingFlags.Static)[0];

            var run = (Action<object[]>)Delegate.CreateDelegate(typeof(Action<object[]>), runMethodInfo);
            return () => run(_parameters);
        }

        private Generator RunStatementBase(StatementSyntax statement) =>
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

        private Generator RunStatement(ForStatementSyntax forStatementSyntax) => ilGenerator =>
        {
            var fromLocal = ilGenerator.DeclareLocal(typeof(int));
            var toLocal = ilGenerator.DeclareLocal(typeof(int));

            var startLabel = ilGenerator.DefineLabel();
            var endLabel = ilGenerator.DefineLabel();

            CalculateExpression<int>(forStatementSyntax.StartExpression).Generator(ilGenerator); // calculate lower bound
            ilGenerator.Emit(OpCodes.Stloc, fromLocal); // store into "from" local variable

            CalculateExpression<int>(forStatementSyntax.EndExpression).Generator(ilGenerator); // calculate upper bound
            ilGenerator.Emit(OpCodes.Stloc, toLocal); // store into "to" local variable

            ilGenerator.MarkLabel(startLabel); //start of the loop

            ilGenerator.Emit(OpCodes.Ldloc, fromLocal); //load the from local
            ilGenerator.Emit(OpCodes.Ldloc, toLocal); //load the to local
            ilGenerator.Emit(OpCodes.Bge, endLabel); // if from >= to, jump to the end

            SetVariable(
                forStatementSyntax.LoopVariableIdentifier.Text,
                new ExpressionGenerator(
                    valueGenerator => valueGenerator.Emit(OpCodes.Ldloc, fromLocal),
                    typeof(int)
                    )
                );

            RunStatementBase(forStatementSyntax.LoopBodyStatement)(ilGenerator); // loop body

            ilGenerator.Emit(OpCodes.Ldloc, fromLocal); // load the lower bound
            ilGenerator.Emit(OpCodes.Ldc_I4_1); // load constant 1
            ilGenerator.Emit(OpCodes.Add); // add
            ilGenerator.Emit(OpCodes.Stloc, fromLocal); // store lower + 1 to lower local variable

            ilGenerator.Emit(OpCodes.Br, startLabel); // jump to the start of the loop

            ilGenerator.MarkLabel(endLabel); // end of the loop
        };

        private Generator RunStatement(WhileStatementSyntax whileStatementSyntax) => ilGenerator =>
        {
            var loopStart = ilGenerator.DefineLabel();
            var loopEnd = ilGenerator.DefineLabel();

            ilGenerator.MarkLabel(loopStart);

            CalculateExpression<bool>(whileStatementSyntax.ConditionExpression).Generator(ilGenerator);

            ilGenerator.Emit(OpCodes.Brfalse, loopEnd);

            RunStatementBase(whileStatementSyntax.LoopBodyStatement)(ilGenerator);

            ilGenerator.Emit(OpCodes.Br, loopStart);

            ilGenerator.MarkLabel(loopEnd);
        };

        private Generator RunStatement(IfStatementSyntax ifStatementSyntax) => ilGenerator =>
        {
            CalculateExpression<bool>(ifStatementSyntax.ConditionExpression).Generator(ilGenerator);

            var elseLabel = ilGenerator.DefineLabel();
            var endLabel = ilGenerator.DefineLabel();
            ilGenerator.Emit(OpCodes.Brfalse, elseLabel);

            RunStatementBase(ifStatementSyntax.SuccessBranchStatement)(ilGenerator);

            ilGenerator.Emit(OpCodes.Br, endLabel);

            ilGenerator.MarkLabel(elseLabel);
            if (ifStatementSyntax.ElseOptionStatement is ElseOptionSyntax elseOptionSytax)
            {
                RunStatementElse(elseOptionSytax)(ilGenerator);
            }

            ilGenerator.MarkLabel(endLabel);
        };

        private Generator RunStatementElse(ElseOptionSyntax elseOptionSyntax) =>
            elseOptionSyntax switch
            {
                ElseStatementSyntax elseStatementSyntax => RunStatementBase(elseStatementSyntax.SuccessBranchStatement),

                ElseIfStatementSyntax elseIfStatementSyntax => ilGenerator =>
                {
                    CalculateExpression<bool>(elseIfStatementSyntax.ConditionExpression).Generator(ilGenerator);

                    var elseLabel = ilGenerator.DefineLabel();
                    var endLabel = ilGenerator.DefineLabel();

                    ilGenerator.Emit(OpCodes.Brfalse, elseLabel);

                    RunStatementBase(elseIfStatementSyntax.SuccessBranchStatement)(ilGenerator);

                    ilGenerator.Emit(OpCodes.Br, endLabel);

                    ilGenerator.MarkLabel(elseLabel);
                    if (elseIfStatementSyntax.ElseOptionSyntax is ElseOptionSyntax elseOptionSytax)
                    {
                        RunStatementElse(elseOptionSytax)(ilGenerator);
                    }

                    ilGenerator.MarkLabel(endLabel);
                }
            };


        private Generator RunStatement(NothingStatementSyntax nothingStatementSyntax) => ilGenerator =>
        {
            ilGenerator.Emit(OpCodes.Nop);
        };

        private Generator RunStatement(BlockStatementSyntax blockStatementSyntax) => ilGenerator =>
        {
            var body = blockStatementSyntax.Body.Select(RunStatementBase).ToList();
            if (body.Any())
            {
                body.ForEach(x => x(ilGenerator));
            }
            else
            {
                ilGenerator.Emit(OpCodes.Nop);
            }
        };

        private Generator RunStatement(LetStatementSyntax letStatementSyntax) => ilGenerator =>
        {
            SetVariable(
                letStatementSyntax.IdentifierToken.Text,
                CalculateExpression(letStatementSyntax.Expression)
                )
            (ilGenerator);
        };
        
        private Generator RunStatement(WriteLineStatementSyntax writeLineStatementSyntax)
        {
            var param = CalculateExpression(writeLineStatementSyntax.Expression);

            var writeLineMethod =
                typeof(LetsTryThisShitAgain.KonnichiwaEmbedding)
                .GetMethod("WriteLine", new[] { param.Type })!;

            return ilGenerator =>
            {
                param.Generator(ilGenerator);
                ilGenerator.Emit(OpCodes.Call, writeLineMethod);
            };
        }
        
        private Generator RunStatement(WriteStatementSyntax writeStatementSyntax)
        {
            var param = CalculateExpression<object>(writeStatementSyntax.Expression);

            var writeLine =
                typeof(LetsTryThisShitAgain.KonnichiwaEmbedding)
                .GetMethod("Write", new[] { param.Type })!;

            return ilGenerator =>
            {
                param.Generator(ilGenerator);
                ilGenerator.Emit(OpCodes.Call, writeLine);
            };
        }

        private ExpressionGenerator CalculateExpression(ExpressionSyntax exp) =>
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

        private ExpressionGenerator Cast(Type targetType, ExpressionGenerator result)
        {
            if (result.Type == targetType)
            {
                return result;
            }
            else if (targetType == typeof(object))
            {
                if (result.Type.IsValueType)
                {
                    return new ExpressionGenerator(
                        ilGenerator =>
                        {
                            result.Generator(ilGenerator);
                            ilGenerator.Emit(OpCodes.Box, result.Type);
                        },
                        typeof(object)
                        );
                }
                else
                {
                    return new ExpressionGenerator(
                        result.Generator,
                        typeof(object)
                        );
                }
            }
            else if (result.Type == typeof(object))
            {
                return new ExpressionGenerator(
                    ilGenerator =>
                    {
                        result.Generator(ilGenerator);

                        Label endLabel = ilGenerator.DefineLabel();
                        Label exceptionLabel = ilGenerator.DefineLabel();

                        ilGenerator.Emit(OpCodes.Dup); // we duplicate the result because brfalse will consume it from the stack
                        ilGenerator.Emit(OpCodes.Isinst, targetType); // test/convert the duplicated value
                        ilGenerator.Emit(OpCodes.Brfalse_S, exceptionLabel); //consume the converted duplicate value and pop it, we have the original value on top
                        if (targetType.IsValueType) // cast the original value to the expected type
                        {
                            ilGenerator.Emit(OpCodes.Unbox_Any, targetType);
                        }
                        else
                        {
                            ilGenerator.Emit(OpCodes.Castclass, targetType);
                        }
                        ilGenerator.Emit(OpCodes.Br_S, endLabel); // jump over the exception branch

                        ilGenerator.MarkLabel(exceptionLabel); // start the exception branch, and we have the original value on top
                        ilGenerator.Emit(
                            OpCodes.Call,
                            typeof(LetsTryThisShitAgain.KonnichiwaEmbedding)
                            .GetMethod(
                                nameof(LetsTryThisShitAgain.KonnichiwaEmbedding.TypeError),
                                BindingFlags.Public | BindingFlags.Static
                                )
                            !.MakeGenericMethod(targetType)
                            ); // emit the embedded runtime error call, which "leaves" the expected result on the stack

                        ilGenerator.MarkLabel(endLabel);
                    },
                    targetType
                    );
            }
            else
            {
                throw new Exception($"Can not convert type {result.Type.Name} to {targetType.Name}.");
            }
        }

        private ExpressionGenerator Cast<T>(ExpressionGenerator expression) => Cast(typeof(T), expression);

        private ExpressionGenerator CalculateExpression<T>(ExpressionSyntax exp) => Cast<T>(CalculateExpression(exp));

        private ExpressionGenerator CalculateExpression(RandomExpressionToken randomExpressionToken)
        {
            return new ExpressionGenerator(
                ilGenerator =>
                {
                    ilGenerator.Emit(OpCodes.Ldloc, _random);
                    CalculateExpression<int>(randomExpressionToken.CeilingExpression).Generator(ilGenerator);

                    ilGenerator.Emit(OpCodes.Call, typeof(Random).GetMethod("Next", new[] { typeof(int) })!);
                },
                typeof(int)
                );
        }

        private ExpressionGenerator CalculateExpression(ReadBoolExpressionSyntax readBoolExpressionSyntax)
        {
            return new ExpressionGenerator(
                ilGenerator =>
                {
                    ilGenerator.Emit(OpCodes.Call, GetMethodInfo(() => LetsTryThisShitAgain.KonnichiwaEmbedding.ReadBool()));
                },
                typeof(bool)
                );
        }

        private ExpressionGenerator CalculateExpression(ReadIntExpressionSyntax readIntExpressionSyntax)
        {
            return new ExpressionGenerator(
                ilGenerator =>
                {
                    ilGenerator.Emit(OpCodes.Call, GetMethodInfo(() => LetsTryThisShitAgain.KonnichiwaEmbedding.ReadInt()));
                },
                typeof(int)
                );
        }

        private ExpressionGenerator CalculateExpression(BinaryExpressionSyntax binaryExpressionSyntax)
        {
            return binaryExpressionSyntax.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.AddKeywordToken => IntegerParameterExpression(OpCodes.Add),
                PunSyntaxKind.SubKeywordToken => IntegerParameterExpression(OpCodes.Sub),
                PunSyntaxKind.MulKeywordToken => IntegerParameterExpression(OpCodes.Mul),
                PunSyntaxKind.DivKeywordToken => IntegerParameterExpression(OpCodes.Div),
                PunSyntaxKind.ModKeywordToken => IntegerParameterExpression(OpCodes.Rem),
                PunSyntaxKind.GtKeywordToken => IntegerComparisonExpression(OpCodes.Cgt),
                PunSyntaxKind.GteKeywordToken => IntegerComparisonExpression(OpCodes.Clt, flipped: true),
                PunSyntaxKind.LtKeywordToken => IntegerComparisonExpression(OpCodes.Clt),
                PunSyntaxKind.LteKeywordToken => IntegerComparisonExpression(OpCodes.Cgt, flipped: true),

                PunSyntaxKind.AndKeywordToken => AndExpression(),
                PunSyntaxKind.OrKeywordToken => OrExpression(),
                PunSyntaxKind.XorKeywordToken => XorExpression(),

                PunSyntaxKind.ConKeywordToken => ConcatExpression(),
                PunSyntaxKind.EqKeywordToken => EqualsParameterExpression(equals: true),
                PunSyntaxKind.NqKeywordToken =>EqualsParameterExpression(equals: false),

                var otherBinaryOperator => throw new Exception($"Unkown binary operator {otherBinaryOperator}")
            };

            ExpressionGenerator IntegerParameterExpression(OpCode opCode) =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        CalculateExpression<int>(binaryExpressionSyntax.FirstParameterExpression).Generator(ilGenerator);
                        CalculateExpression<int>(binaryExpressionSyntax.SecondParameterExpression).Generator(ilGenerator);
                        ilGenerator.Emit(opCode);
                    },
                    typeof(int)
                    );

            ExpressionGenerator IntegerComparisonExpression(OpCode opCode, bool flipped = false) =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        var first = binaryExpressionSyntax.FirstParameterExpression;
                        var second = binaryExpressionSyntax.SecondParameterExpression;

                        if (flipped)
                        {
                            (first, second) = (second, first);
                        }

                        CalculateExpression<int>(first).Generator(ilGenerator);
                        CalculateExpression<int>(second).Generator(ilGenerator);

                        ilGenerator.Emit(opCode);
                    },
                    typeof(bool)
                    );

            ExpressionGenerator AndExpression() =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        var falseLabel = ilGenerator.DefineLabel();
                        var endLabel = ilGenerator.DefineLabel();

                        CalculateExpression<bool>(binaryExpressionSyntax.FirstParameterExpression).Generator(ilGenerator);

                        ilGenerator.Emit(OpCodes.Brfalse, falseLabel);

                        CalculateExpression<bool>(binaryExpressionSyntax.SecondParameterExpression).Generator(ilGenerator);
                        ilGenerator.Emit(OpCodes.Br, endLabel);

                        ilGenerator.MarkLabel(falseLabel);
                        ilGenerator.Emit(OpCodes.Ldc_I4_0);

                        ilGenerator.MarkLabel(endLabel);
                    },
                    typeof(bool));

            ExpressionGenerator OrExpression() =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        var trueLabel = ilGenerator.DefineLabel();
                        var endLabel = ilGenerator.DefineLabel();

                        CalculateExpression<bool>(binaryExpressionSyntax.FirstParameterExpression).Generator(ilGenerator);

                        ilGenerator.Emit(OpCodes.Brtrue, trueLabel);

                        CalculateExpression<bool>(binaryExpressionSyntax.SecondParameterExpression).Generator(ilGenerator);
                        ilGenerator.Emit(OpCodes.Br, endLabel);

                        ilGenerator.MarkLabel(trueLabel);
                        ilGenerator.Emit(OpCodes.Ldc_I4_1);

                        ilGenerator.MarkLabel(endLabel);
                    },
                    typeof(bool));

            ExpressionGenerator XorExpression() =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        CalculateExpression<bool>(binaryExpressionSyntax.FirstParameterExpression).Generator(ilGenerator);
                        CalculateExpression<bool>(binaryExpressionSyntax.SecondParameterExpression).Generator(ilGenerator);


                        ilGenerator.Emit(OpCodes.Xor);
                    },
                    typeof(bool)
                    );

            ExpressionGenerator EqualsParameterExpression(bool equals) =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        var first = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression);
                        var second = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression);

                        if (first.Type == typeof(object) && second.Type == typeof(object))
                        {
                            first.Generator(ilGenerator);
                            second.Generator(ilGenerator);

                            ilGenerator.Emit(
                                OpCodes.Call,
                                GetMethodInfo(() => LetsTryThisShitAgain.KonnichiwaEmbedding.IsEqual(new object(), new object()))
                                );
                        }
                        else if (first.Type == typeof(object))
                        {
                            Cast(second.Type, first)
                                .Generator(ilGenerator);
                            second.Generator(ilGenerator);

                            ilGenerator.Emit(OpCodes.Ceq);
                        }
                        else if (second.Type == typeof(object))
                        {
                            first.Generator(ilGenerator);
                            Cast(first.Type, second)
                                .Generator(ilGenerator);

                            ilGenerator.Emit(OpCodes.Ceq);
                        }
                        else if (second.Type != first.Type)
                        {
                            throw new Exception("Comparing values of different types.");
                        }
                        else
                        {
                            first.Generator(ilGenerator);
                            second.Generator(ilGenerator);
                            ilGenerator.Emit(OpCodes.Ceq);
                        }

                        if (!equals)
                        {
                            ilGenerator.Emit(OpCodes.Ldc_I4_1);
                            ilGenerator.Emit(OpCodes.Xor);
                        }
                    },
                    typeof(bool)
                    );

            ExpressionGenerator ConcatExpression() =>
                new ExpressionGenerator(
                    ilGenerator =>
                    {
                        var first = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression);
                        var second = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression);

                        first.Generator(ilGenerator);
                        if (first.Type != typeof(string))
                        {
                            var toString = typeof(LetsTryThisShitAgain.KonnichiwaEmbedding).GetMethod("ToString", new[] { first.Type });
                            ilGenerator.Emit(OpCodes.Call, toString);
                        }

                        second.Generator(ilGenerator);
                        if (second.Type != typeof(string))
                        {
                            var toString = typeof(LetsTryThisShitAgain.KonnichiwaEmbedding).GetMethod("ToString", new[] { second.Type });
                            ilGenerator.Emit(OpCodes.Call, toString);
                        }

                        ilGenerator.Emit(
                            OpCodes.Call,
                            GetMethodInfo(() => LetsTryThisShitAgain.KonnichiwaEmbedding.Concat("", ""))
                            );
                    },
                    typeof(string)
                    );
        }

        private ExpressionGenerator CalculateExpression(UnaryExpressionSyntax unaryExpressionSyntax)
        {
            if (unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind == PunSyntaxKind.NotKeywordToken)
            {
                return new ExpressionGenerator(
                    ilGenerator =>
                    {
                        CalculateExpression<bool>(unaryExpressionSyntax.ParameterExpression).Generator(ilGenerator);
                        ilGenerator.Emit(OpCodes.Ldc_I4_1);
                        ilGenerator.Emit(OpCodes.Xor);
                    },
                    typeof(bool)
                    );
            }
            else
            {
                throw new Exception($"Unknown unary operator {unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind}");
            }
        }

        private ExpressionGenerator CalculateExpression(BracketExpressionSyntax bracketExpressionSyntax) =>
            CalculateExpression(bracketExpressionSyntax.InnerExpression);

        private ExpressionGenerator CalculateExpression(IdentifierExpressionSyntax identifierExpressionSyntax)
        {
            var variable = _variables[identifierExpressionSyntax.IdentifierToken.Text.ToLower()];

            return new ExpressionGenerator(
                ilGenerator =>
                {
                    ilGenerator.Emit(OpCodes.Ldloc, variable);
                },
                variable.LocalType
                );
        }

        private ExpressionGenerator CalculateExpression(LiteralExpressionSyntax literalExpressionSyntax) =>
            new ExpressionGenerator(
                (ILGenerator ilGenerator) =>
                {
                    switch (literalExpressionSyntax.literalToken.Value)
                    {
                        case int n:
                            ilGenerator.Emit(OpCodes.Ldc_I4, n);
                            break;
                        case true:
                            ilGenerator.Emit(OpCodes.Ldc_I4_1);
                            break;
                        case false:
                            ilGenerator.Emit(OpCodes.Ldc_I4_0);
                            break;
                        case string s:
                            ilGenerator.Emit(OpCodes.Ldstr, s);
                            break;
                        default:
                            throw new Exception("Unhandled type");
                    }
                },
                literalExpressionSyntax.literalToken.Value!.GetType()
            );


        private ExpressionGenerator CalculateExpression(ReadLineExpressionSyntax readLineExpressionSyntax) =>
            new ExpressionGenerator(
                ilGenerator =>
                {
                    ilGenerator.Emit(OpCodes.Call, GetMethodInfo(() => Console.ReadLine()));
                },
                typeof(string)
                );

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
        private MethodInfo SetVariableMethodInfo(Type variableType) =>
           ChooseMethod(
               variableType,
               () => LetsTryThisShitAgain.KonnichiwaEmbedding.SetIntVariable(null, string.Empty, 0),
               () => LetsTryThisShitAgain.KonnichiwaEmbedding.SetBoolVariable(null, string.Empty, false),
               () => LetsTryThisShitAgain.KonnichiwaEmbedding.SetStringVariable(null, string.Empty, ""),
               () => LetsTryThisShitAgain.KonnichiwaEmbedding.SetVariable(null, string.Empty, new object())
               );

        private Generator SetVariable(string identifier, ExpressionGenerator value) => ilGenerator =>
        {
            var variable = _variables[identifier.ToLower()];

            Cast(variable.LocalType, value)
                .Generator(ilGenerator);

            ilGenerator.Emit(OpCodes.Stloc, variable);
        };
    }
}
