using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Puns.Eval
{
    class PunEvalNoBoxing
    {
        enum PunType
        {
            Int,
            Bool,
            String
        }
        readonly struct PunValue
        {
            public readonly PunType Type;
            readonly int IntValue;
            readonly string StringValue;

            public PunValue(PunType type, int intValue, string stringValue)
            {
                Type = type;
                IntValue = intValue;
                StringValue = stringValue;
            }

            public static PunValue Int(int i) => new PunValue(PunType.Int, i, string.Empty);
            public static PunValue Bool(bool i) => new PunValue(PunType.Bool, Convert.ToInt32(i), string.Empty);
            public static PunValue String(string s) => new PunValue(PunType.String, default, s);
            public bool IsInt(out int value)
            {
                value = IntValue;
                return Type == PunType.Int;
            }
            public bool IsBool(out bool value)
            {
                value = IntValue == 1;
                return Type == PunType.Bool;
            }
            public bool IsString(out string value)
            {
                value = StringValue;
                return Type == PunType.String;
            }
            public override string ToString() =>
                Type switch
                {
                    PunType.String => StringValue,
                    PunType.Int => IntValue.ToString(),
                    PunType.Bool => (IntValue > 0).ToString()
                };
            public int GetInt() => IsInt(out var x) ? x : throw new Exception($"Expected {typeof(int)}, but actual expression was {Type}");
            public bool GetBool() => IsBool(out var x) ? x : throw new Exception($"Expected {typeof(bool)}, but actual expression was {Type}");
            public string GetString() => IsString(out var x) ? x : throw new Exception($"Expected {typeof(string)}, but actual expression was {Type}");
            public static PunValue Parse(object o) =>
                o switch
                {
                    int i => Int(i),
                    bool b => Bool(b),
                    string s => String(s),
                    _ => throw new Exception($"Pun parameters can only be int, bool or string. Type was {o?.GetType()?.Name ?? "null"}.")
                };
        }

        PunSyntax _pun;
        Dictionary<string, PunValue> _variables;
        Random _random;

        public PunEvalNoBoxing(PunSyntax pun, params object[] parameters)
        {
            _pun = pun;
            _variables = new Dictionary<string, PunValue>();
            _random = new Random();
            for (int i = 0; i < parameters.Length; i++)
            {
                object parameter = parameters[i];
                _variables.Add($"param{i}", PunValue.Parse(parameter));
            }
        }

        private PunValue? GetVariable(string variableName)
        {
            if (_variables.TryGetValue(variableName.ToLower(), out PunValue value))
            {
                return value;
            }
            else return null;
        }

        private void SetVariable(string variableName, PunValue value)
        {
            _variables[variableName.ToLower()] = value;
        }

        private void RemoveVariable(string variableName)
        {
            _variables.Remove(variableName.ToLower());
        }

        public void Tell()
        {
            foreach (StatementSyntax stmt in _pun.Statements)
            {
                RunStatement(stmt);
            }
        }

        private void RunStatement(StatementSyntax stmt)
        {
            switch (stmt)
            {
                case ForStatementSyntax forStatement:
                    RunStatement(forStatement);
                    break;
                case WhileStatementSyntax whileStatement:
                    RunStatement(whileStatement);
                    break;
                case BlockStatementSyntax blockStatement:
                    RunStatement(blockStatement);
                    break;
                case IfStatementSyntax ifStatement:
                    RunStatement(ifStatement);
                    break;
                case ElseStatementSyntax elseStatementSyntax:
                    RunStatement(elseStatementSyntax);
                    break;
                case ElseIfStatementSyntax elseIfStatement:
                    RunStatement(elseIfStatement);
                    break;
                case NothingStatementSyntax nop:
                    RunStatement(nop);
                    break;
                case WriteStatementSyntax writeStatement:
                    RunStatement(writeStatement);
                    break;
                case WriteLineStatementSyntax writeLineStatement:
                    RunStatement(writeLineStatement);
                    break;
                case LetStatementSyntax letStatement:
                    RunStatement(letStatement);
                    break;
                default:
                    throw new Exception("Unknown statement");
            }
        }

        private void RunStatement(ForStatementSyntax forStatement)
        {
            int currentValue = CalculateExpression(forStatement.StartExpression).GetInt();
            int upperBound = CalculateExpression(forStatement.EndExpression).GetInt();
            string identifier = forStatement.LoopVariableIdentifier.Text;
            if (GetVariable(identifier) is object)
            {
                throw new Exception($"Variable '{identifier}' is already taken.");
            }
            while (currentValue <= upperBound)
            {
                SetVariable(forStatement.LoopVariableIdentifier.Text, PunValue.Int(currentValue));
                RunStatement(forStatement.LoopBodyStatement);
                ++currentValue;
            }
            RemoveVariable(identifier);
        }

        private void RunStatement(WhileStatementSyntax whileStatement)
        {
            var condition = whileStatement.ConditionExpression;
            while (CalculateExpression(condition).GetBool())
            {
                RunStatement(whileStatement.LoopBodyStatement);
            }
        }

        private void RunStatement(BlockStatementSyntax blockStatement)
        {
            foreach (var stmt in blockStatement.Body)
            {
                RunStatement(stmt);
            }
        }

        private void RunStatement(IfStatementSyntax ifStatement)
        {
            if (CalculateExpression(ifStatement.ConditionExpression).GetBool())
            {
                RunStatement(ifStatement.SuccessBranchStatement);
            }
            else if (ifStatement.ElseOptionStatement is ElseOptionSyntax elseOption)
            {
                RunStatement(elseOption);
            }
        }

        private void RunStatement(ElseStatementSyntax elseStatement)
        {
            // if we got here we know we have to execute it
            RunStatement(elseStatement.SuccessBranchStatement);
        }

        private void RunStatement(ElseIfStatementSyntax elseIfStatement)
        {
            if (CalculateExpression(elseIfStatement.ConditionExpression).GetBool())
            {
                RunStatement(elseIfStatement.SuccessBranchStatement);
            }
            else if (elseIfStatement.ElseOptionSyntax is ElseOptionSyntax elseOption)
            {
                RunStatement(elseOption);
            }
        }

        private void RunStatement(NothingStatementSyntax _)
        {
            // ;)
        }

        private void RunStatement(WriteStatementSyntax writeStatement)
        {
            var parameter = CalculateExpression(writeStatement.Expression);
            string text = parameter.ToString();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '_')
                {
                    Console.Write(' ');
                }
                else
                {
                    Console.Write(text[i]);
                }
            }
        }

        private void RunStatement(WriteLineStatementSyntax writeLineStatement)
        {
            var parameter = CalculateExpression(writeLineStatement.Expression);
            string text = parameter.ToString();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '_')
                {
                    Console.Write(' ');
                }
                else
                {
                    Console.Write(text[i]);
                }
            }
            Console.WriteLine( );
        }

        private void RunStatement(LetStatementSyntax letStatement)
        {
            var identifier = letStatement.IdentifierToken.Text;
            var value = CalculateExpression(letStatement.Expression);
            SetVariable(identifier, value);
        }

        private PunValue CalculateExpression(ExpressionSyntax exp)
        {
            return exp switch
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
        }

        private PunValue CalculateExpression(LiteralExpressionSyntax literal)
        {
            return PunValue.Parse(literal.literalToken.Value!);
        }

        private PunValue CalculateExpression(IdentifierExpressionSyntax identifier)
        {
            return GetVariable(identifier.IdentifierToken.Text)
                ?? throw new Exception($"Nem emlékszem hogy mondtad volna már, hogy '{identifier.IdentifierToken.Text}'");
        }

        private PunValue CalculateExpression(BracketExpressionSyntax bracketExpression)
        {
            return CalculateExpression(bracketExpression.InnerExpression);
        }

        private PunValue CalculateExpression(UnaryExpressionSyntax unaryExpression)
        {
            return unaryExpression.UnaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.NotKeywordToken => PunValue.Bool(!CalculateExpression(unaryExpression.ParameterExpression).GetBool()),
                var other => throw new Exception($"Unknown unary operator {other}")
            };
        }

        private PunValue CalculateExpression(BinaryExpressionSyntax binaryExpression)
        {
            PunValue Eval(ExpressionSyntax e) => CalculateExpression(e);

            var left = binaryExpression.FirstParameterExpression;
            var right = binaryExpression.SecondParameterExpression;
            return binaryExpression.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.EqKeywordToken =>
                    PunValue.Bool(Eval(left) is var x1 &&
                    Eval(right) is var x2 &&
                    (x1.Type == x2.Type
                        ? x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )),
                PunSyntaxKind.NqKeywordToken =>
                    PunValue.Bool(Eval(left) is var x1 &&
                    Eval(right) is var x2 &&
                    (x1.Type == x2.Type
                        ? !x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )),
                PunSyntaxKind.OrKeywordToken => PunValue.Bool(Eval(left).GetBool() || Eval(right).GetBool()),
                PunSyntaxKind.AndKeywordToken => PunValue.Bool(Eval(left).GetBool() && Eval(right).GetBool()),
                PunSyntaxKind.XorKeywordToken => PunValue.Bool(Eval(left).GetBool() ^ Eval(right).GetBool()),

                PunSyntaxKind.AddKeywordToken => PunValue.Int(Eval(left).GetInt() + Eval(right).GetInt()),
                PunSyntaxKind.SubKeywordToken => PunValue.Int(Eval(left).GetInt() - Eval(right).GetInt()),
                PunSyntaxKind.MulKeywordToken => PunValue.Int(Eval(left).GetInt() * Eval(right).GetInt()),
                PunSyntaxKind.DivKeywordToken => PunValue.Int(Eval(left).GetInt() / Eval(right).GetInt()),
                PunSyntaxKind.ModKeywordToken => PunValue.Int(Eval(left).GetInt() % Eval(right).GetInt()),

                PunSyntaxKind.ConKeywordToken => PunValue.String($"{Eval(left)}{Eval(right)}"),

                PunSyntaxKind.LtKeywordToken => PunValue.Bool(Eval(left).GetInt() < Eval(right).GetInt()),
                PunSyntaxKind.LteKeywordToken => PunValue.Bool(Eval(left).GetInt() <= Eval(right).GetInt()),
                PunSyntaxKind.GtKeywordToken => PunValue.Bool(Eval(left).GetInt() > Eval(right).GetInt()),
                PunSyntaxKind.GteKeywordToken => PunValue.Bool(Eval(left).GetInt() >= Eval(right).GetInt()),
                _ => throw new Exception($"Unkown binary operator {binaryExpression.BinaryOperatorToken.SyntaxKind}")
            };
        }

        private PunValue CalculateExpression(ReadIntExpressionSyntax readIntExpression)
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return PunValue.Int(result);
        }

        private PunValue CalculateExpression(ReadLineExpressionSyntax readStringExpression)
        {
            return PunValue.String(Console.ReadLine());
        }

        private PunValue CalculateExpression(ReadBoolExpressionSyntax readBoolExpression)
        {
            string line = System.Console.ReadLine();
            List<string> trues = new() { "true", "t", "yes", "y", "igaz", "i" };
            List<string> falses = new() { "false", "f", "no", "n", "hamis", "h" };
            while (true)
            {
                if (trues.Contains(line.ToLower()))
                {
                    return PunValue.Bool(true);
                }
                else if (falses.Contains(line.ToLower()))
                {
                    return PunValue.Bool(false);
                }
                else
                {
                    System.Console.WriteLine("Nem sikerült igaz/hamis értéket beolvasni, próbáld újra.");
                    line = System.Console.ReadLine();
                }
            }
        }

        private PunValue CalculateExpression(RandomExpressionToken randomExpression)
        {
            return PunValue.Int(_random.Next(CalculateExpression(randomExpression.CeilingExpression).GetInt()));
        }
    }
}
