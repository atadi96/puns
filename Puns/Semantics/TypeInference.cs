using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using InferenceInfo = System.Collections.Generic.Dictionary<string, System.Type>;
namespace Puns.Semantics
{
    using Generator = InferenceInfo;
    record ExpressionGenerator(System.Type Type);

    class TypeInference
    {


        private readonly InferenceInfo _variableTypes = new InferenceInfo();
        private readonly Syntax.PunSyntax _pun;

        public TypeInference(PunSyntax pun)
        {
            _pun = pun;
        }

        public void Infer(bool types = true)
        {
            foreach (var stmt in _pun.Statements)
            {
                RunStatementBase(stmt);
            }

            if (!types)
            {
                foreach (var variable in _variableTypes.Keys.ToList())
                {
                    _variableTypes[variable] = typeof(object);
                }
            }
        }

        public IEnumerable<(string, Type)> Variables() =>
            _variableTypes.Select(kv => (kv.Key, kv.Value));

        public Type GetVariableType(string variableName) =>
            _variableTypes.TryGetValue(variableName.ToLower(), out var type)
                ? type
                : typeof(object);

        private void RunStatementBase(StatementSyntax statement)
        {
            switch (statement)
            {
                case ForStatementSyntax forStatement:
                    UpdateVariable(forStatement.LoopVariableIdentifier.Text, typeof(int));
                    RunStatementBase(forStatement.LoopBodyStatement);
                    break;
                case WhileStatementSyntax whileStatement:
                    RunStatementBase(whileStatement.LoopBodyStatement);
                    break;
                case BlockStatementSyntax blockStatement:
                    foreach (var stmt in blockStatement.Body)
                    {
                        RunStatementBase(stmt);
                    }
                    break;
                case IfStatementSyntax ifStatement:
                    RunStatementBase(ifStatement.SuccessBranchStatement);
                    if (ifStatement.ElseOptionStatement is ElseOptionSyntax ifElseStatement)
                    {
                        RunStatementBase(ifElseStatement);
                    }
                    break;
                case ElseIfStatementSyntax elseIfStatement:
                    RunStatementBase(elseIfStatement.SuccessBranchStatement);
                    if (elseIfStatement.ElseOptionSyntax is ElseOptionSyntax elseOptionStatement)
                    {
                        RunStatementBase(elseOptionStatement);
                    }
                    break;
                case ElseStatementSyntax elseStatement:
                    RunStatementBase(elseStatement.SuccessBranchStatement);
                    break;
                case NothingStatementSyntax _nop:
                    break;
                case WriteStatementSyntax _writeStatement:
                    break;
                case WriteLineStatementSyntax _writeLineStatement:
                    break;
                case LetStatementSyntax letStatement:
                    UpdateVariable(
                        letStatement.IdentifierToken.Text,
                        CalculateExpression(letStatement.Expression).Type
                        );
                    break;
                default:
                    throw new Exception("Unknown statement");
            };
        }

        private void UpdateVariable(string name, Type type)
        {
            name = name.ToLower();
            if (_variableTypes.TryGetValue(name, out var inferredType))
            {
                if (inferredType != type)
                {
                    _variableTypes[name] = typeof(object);
                }
            }
            else
            {
                _variableTypes[name] = type;
            }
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

        //private ExpressionGenerator CalculateExpression<T>(ExpressionSyntax exp) => Cast<T>(CalculateExpression(exp));

        private ExpressionGenerator CalculateExpression(RandomExpressionToken randomExpressionToken) => new ExpressionGenerator(typeof(int));

        private ExpressionGenerator CalculateExpression(ReadBoolExpressionSyntax readBoolExpressionSyntax) => new ExpressionGenerator(typeof(bool));

        private ExpressionGenerator CalculateExpression(ReadIntExpressionSyntax readIntExpressionSyntax) => new ExpressionGenerator(typeof(int));

        private ExpressionGenerator CalculateExpression(BinaryExpressionSyntax binaryExpressionSyntax)
        {
            return binaryExpressionSyntax.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.AddKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.SubKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.MulKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.DivKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.ModKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.GtKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.GteKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.LtKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.LteKeywordToken => IntegerComparisonExpression(),

                PunSyntaxKind.AndKeywordToken => BoolParameterExpression(),
                PunSyntaxKind.OrKeywordToken => BoolParameterExpression(),
                PunSyntaxKind.XorKeywordToken => BoolParameterExpression(),

                PunSyntaxKind.ConKeywordToken => ConcatExpression(),
                PunSyntaxKind.EqKeywordToken => EqualsParameterExpression(),
                PunSyntaxKind.NqKeywordToken => EqualsParameterExpression(),

                var otherBinaryOperator => throw new Exception($"Unkown binary operator {otherBinaryOperator}")
            };

            ExpressionGenerator IntegerParameterExpression()
            {
                return new(typeof(int));
            }
            
            ExpressionGenerator IntegerComparisonExpression()
            {
                return new(typeof(bool));
            }

            ExpressionGenerator BoolParameterExpression()
            {
                return new(typeof(bool));
            }

            ExpressionGenerator EqualsParameterExpression() =>
                new ExpressionGenerator(typeof(bool));

            ExpressionGenerator ConcatExpression() => new ExpressionGenerator(typeof(string));
        }

        private ExpressionGenerator CalculateExpression(UnaryExpressionSyntax unaryExpressionSyntax)
        {
            if (unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind == PunSyntaxKind.NotKeywordToken)
            {
                if (CalculateExpression(unaryExpressionSyntax.ParameterExpression).Type == typeof(bool))
                {
                    return new ExpressionGenerator(typeof(bool));
                }
                else
                {
                    return new ExpressionGenerator(typeof(object));
                }
            }
            else
            {
                throw new Exception($"Unknown unary operator {unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind}");
            }
        }

        private ExpressionGenerator CalculateExpression(BracketExpressionSyntax bracketExpressionSyntax) =>
            CalculateExpression(bracketExpressionSyntax.InnerExpression);

        private ExpressionGenerator CalculateExpression(IdentifierExpressionSyntax identifierExpressionSyntax) =>
            _variableTypes.TryGetValue(identifierExpressionSyntax.IdentifierToken.Text.ToLower(), out var inferredType)
                ? new(inferredType)
                : new(typeof(object));

        private ExpressionGenerator CalculateExpression(LiteralExpressionSyntax literalExpressionSyntax) =>
            new ExpressionGenerator(literalExpressionSyntax.literalToken.Value!.GetType());


        private ExpressionGenerator CalculateExpression(ReadLineExpressionSyntax readLineExpressionSyntax) =>
            new(typeof(string));
    }
}
/*
namespace Puns.Semantics
{
    using Generator = InferenceInfo;
    record ExpressionGenerator(System.Type Type);

    class TypeInference
    {


        private readonly InferenceInfo _variableTypes = new InferenceInfo();
        private readonly Syntax.PunSyntax _pun;

        public TypeInference(PunSyntax pun)
        {
            _pun = pun;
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

        private void UpdateVariable(Generator variableTypes, string name, Type type)
        {
            if (variableTypes.TryGetValue(name, out var inferredType))
            {
                if (inferredType != type)
                {
                    _variableTypes[name] = typeof(object);
                }
            }
            else
            {
                variableTypes[name] = type;
            }
        }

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

            ilGenerator.Emit(OpCodes.Ldloc, _evalState); // param1: the evalState
            ilGenerator.Emit(OpCodes.Ldstr, forStatementSyntax.LoopVariableIdentifier.Text); // param2: variable name
            ilGenerator.Emit(OpCodes.Ldloc, fromLocal); //param3: current value
            ilGenerator.Emit(OpCodes.Call, GetMethodInfo(() => LetsTryThisShitAgain.KonnichiwaEmbedding.SetVariable(null!, string.Empty, null!))); // set the variable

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

        private Generator RunStatement(BlockStatementSyntax blockStatementSyntax)
        {
            var generator = new Generator();
            foreach (var statement in blockStatementSyntax.Body)
            {

            }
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

        private Generator RunStatement(LetStatementSyntax letStatementSyntax)
        {
            var generator = new Generator();
            UpdateVariable(generator, letStatementSyntax.IdentifierToken.Text, CalculateExpression(letStatementSyntax.Expression).Type);
            return generator;
        }

        private Generator RunStatement(WriteLineStatementSyntax writeLineStatementSyntax) => new Generator();

        private Generator RunStatement(WriteStatementSyntax writeStatementSyntax) => new Generator();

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

        //private ExpressionGenerator CalculateExpression<T>(ExpressionSyntax exp) => Cast<T>(CalculateExpression(exp));

        private ExpressionGenerator CalculateExpression(RandomExpressionToken randomExpressionToken) => new ExpressionGenerator(typeof(int));

        private ExpressionGenerator CalculateExpression(ReadBoolExpressionSyntax readBoolExpressionSyntax) => new ExpressionGenerator(typeof(bool));

        private ExpressionGenerator CalculateExpression(ReadIntExpressionSyntax readIntExpressionSyntax) => new ExpressionGenerator(typeof(int));

        private ExpressionGenerator CalculateExpression(BinaryExpressionSyntax binaryExpressionSyntax)
        {
            return binaryExpressionSyntax.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.AddKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.SubKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.MulKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.DivKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.ModKeywordToken => IntegerParameterExpression(),
                PunSyntaxKind.GtKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.GteKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.LtKeywordToken => IntegerComparisonExpression(),
                PunSyntaxKind.LteKeywordToken => IntegerComparisonExpression(),

                PunSyntaxKind.AndKeywordToken => BoolParameterExpression(),
                PunSyntaxKind.OrKeywordToken => BoolParameterExpression(),
                PunSyntaxKind.XorKeywordToken => BoolParameterExpression(),

                PunSyntaxKind.ConKeywordToken => ConcatExpression(),
                PunSyntaxKind.EqKeywordToken => EqualsParameterExpression(),
                PunSyntaxKind.NqKeywordToken => EqualsParameterExpression(),

                var otherBinaryOperator => throw new Exception($"Unkown binary operator {otherBinaryOperator}")
            };

            ExpressionGenerator IntegerParameterExpression()
            {
                var left = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression).Type;
                var right = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression).Type;
                if (left == typeof(int) && right == typeof(int))
                {
                    return new(typeof(int));
                }
                else
                {
                    return new(typeof(object));
                }
            }

            ExpressionGenerator IntegerComparisonExpression()
            {
                var left = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression).Type;
                var right = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression).Type;
                if (left == typeof(int) && right == typeof(int))
                {
                    return new(typeof(bool));
                }
                else
                {
                    return new(typeof(object));
                }
            }

            ExpressionGenerator BoolParameterExpression()
            {
                var left = CalculateExpression(binaryExpressionSyntax.FirstParameterExpression).Type;
                var right = CalculateExpression(binaryExpressionSyntax.SecondParameterExpression).Type;
                if (left == typeof(bool) && right == typeof(bool))
                {
                    return new(typeof(bool));
                }
                else
                {
                    return new(typeof(int));
                }
            }
            ExpressionGenerator EqualsParameterExpression() =>
                new ExpressionGenerator(typeof(bool));

            ExpressionGenerator ConcatExpression() => new ExpressionGenerator(typeof(string));
        }

        private ExpressionGenerator CalculateExpression(UnaryExpressionSyntax unaryExpressionSyntax)
        {
            if (unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind == PunSyntaxKind.NotKeywordToken)
            {
                if (CalculateExpression(unaryExpressionSyntax.ParameterExpression).Type == typeof(bool))
                {
                    return new ExpressionGenerator(typeof(bool));
                }
                else
                {
                    return new ExpressionGenerator(typeof(object));
                }
            }
            else
            {
                throw new Exception($"Unknown unary operator {unaryExpressionSyntax.UnaryOperatorToken.SyntaxKind}");
            }
        }

        private ExpressionGenerator CalculateExpression(BracketExpressionSyntax bracketExpressionSyntax) =>
            CalculateExpression(bracketExpressionSyntax.InnerExpression);

        private ExpressionGenerator CalculateExpression(IdentifierExpressionSyntax identifierExpressionSyntax) =>
            _variableTypes.TryGetValue(identifierExpressionSyntax.IdentifierToken.Text, out var inferredType)
                ? new(inferredType)
                : new(typeof(object));

        private ExpressionGenerator CalculateExpression(LiteralExpressionSyntax literalExpressionSyntax) =>
            new ExpressionGenerator(literalExpressionSyntax.literalToken.Value!.GetType());


        private ExpressionGenerator CalculateExpression(ReadLineExpressionSyntax readLineExpressionSyntax) =>
            new(typeof(string));
    }
}
*/