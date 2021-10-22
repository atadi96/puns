using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Puns.Eval
{
    class PunEvalNoDynamic
    {
        PunSyntax _pun;
        Dictionary<string, object?> _variables;
        Random _random;

        public PunEvalNoDynamic(PunSyntax pun, params object[] parameters)
        {
            _pun = pun;
            _variables = new Dictionary<string, object?>();
            _random = new Random();
            for (int i = 0; i < parameters.Length; i++)
            {
                object parameter = parameters[i];
                if (parameter is int || parameter is bool || parameter is string)
                {
                    _variables.Add($"param{i}", parameters[i]);
                }
                else
                {
                    throw new Exception($"Pun parameters can only be int, bool or string. Type was {parameter?.GetType()?.Name ?? "null"}.");
                }
            }
        }

        private object? GetVariable(string variableName)
        {
            if (_variables.TryGetValue(variableName.ToLower(), out object? value))
            {
                return value;
            }
            else return null;
        }

        private void SetVariable(string variableName, object value)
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

        //private void RunStatement(ElseOptionSyntax stmt) => RunStatement((dynamic)stmt);

        private void RunStatement(ForStatementSyntax forStatement)
        {
            int currentValue = CalculateExpression<int>(forStatement.StartExpression);
            int upperBound = CalculateExpression<int>(forStatement.EndExpression);
            string identifier = forStatement.LoopVariableIdentifier.Text;
            if (GetVariable(identifier) is object)
            {
                throw new Exception($"Variable '{identifier}' is already taken.");
            }
            while (currentValue <= upperBound)
            {
                SetVariable(forStatement.LoopVariableIdentifier.Text, currentValue);
                RunStatement(forStatement.LoopBodyStatement);
                ++currentValue;
            }
            RemoveVariable(identifier);
        }

        private void RunStatement(WhileStatementSyntax whileStatement)
        {
            var condition = whileStatement.ConditionExpression;
            while (CalculateExpression<bool>(condition))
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
            if (CalculateExpression<bool>(ifStatement.ConditionExpression))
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
            if (CalculateExpression<bool>(elseIfStatement.ConditionExpression))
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
            object parameter = CalculateExpression<object>(writeStatement.Expression);
            System.Console.Write(
                parameter switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    _ => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
            );
        }

        private void RunStatement(WriteLineStatementSyntax writeLineStatement)
        {
            object parameter = CalculateExpression<object>(writeLineStatement.Expression);
            System.Console.WriteLine(
                parameter switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    _ => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
            );
        }

        private void RunStatement(LetStatementSyntax letStatement)
        {
            var identifier = letStatement.IdentifierToken.Text;
            object value = CalculateExpression<object>(letStatement.Expression);
            SetVariable(identifier, value);
        }

        private T CalculateExpression<T>(ExpressionSyntax exp)
        {
            object result =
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
            if (result is T r)
            {
                return r;
            }
            else
            {
                throw new Exception($"Expected {typeof(T)}, but actual expression was {result?.GetType()?.Name ?? "null"}");
            }
        }

        private object CalculateExpression(LiteralExpressionSyntax literal)
        {
            return literal.literalToken.Value!;
        }

        private object CalculateExpression(IdentifierExpressionSyntax identifier)
        {
            return GetVariable(identifier.IdentifierToken.Text)
                ?? throw new Exception($"Nem emlékszem hogy mondtad volna már, hogy '{identifier.IdentifierToken.Text}'");
        }

        private object CalculateExpression(BracketExpressionSyntax bracketExpression)
        {
            return CalculateExpression<object>(bracketExpression.InnerExpression);
        }

        private object CalculateExpression(UnaryExpressionSyntax unaryExpression)
        {
            return unaryExpression.UnaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.NotKeywordToken => !(CalculateExpression<bool>(unaryExpression.ParameterExpression)),
                var other => throw new Exception($"Unknown unary operator {other}")
            };
        }

        private object CalculateExpression(BinaryExpressionSyntax binaryExpression)
        {
            T Eval<T>(ExpressionSyntax e) => CalculateExpression<T>(e);

            var left = binaryExpression.FirstParameterExpression;
            var right = binaryExpression.SecondParameterExpression;
            return binaryExpression.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.EqKeywordToken =>
                    Eval<object>(left) is object x1 &&
                    Eval<object>(right) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    ),
                PunSyntaxKind.NqKeywordToken =>
                    Eval<object>(left) is object x1 &&
                    Eval<object>(right) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? !x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    ),
                PunSyntaxKind.OrKeywordToken => Eval<bool>(left) || Eval<bool>(right),
                PunSyntaxKind.AndKeywordToken => Eval<bool>(left) && Eval<bool>(right),
                PunSyntaxKind.XorKeywordToken => Eval<bool>(left) ^ Eval<bool>(right),

                PunSyntaxKind.AddKeywordToken => Eval<int>(left) + Eval<int>(right),
                PunSyntaxKind.SubKeywordToken => Eval<int>(left) - Eval<int>(right),
                PunSyntaxKind.MulKeywordToken => Eval<int>(left) * Eval<int>(right),
                PunSyntaxKind.DivKeywordToken => Eval<int>(left) / Eval<int>(right),
                PunSyntaxKind.ModKeywordToken => Eval<int>(left) % Eval<int>(right),

                PunSyntaxKind.ConKeywordToken => $"{Eval<object>(left)}{Eval<object>(right)}",

                PunSyntaxKind.LtKeywordToken => Eval<int>(left) < Eval<int>(right),
                PunSyntaxKind.LteKeywordToken => Eval<int>(left) <= Eval<int>(right),
                PunSyntaxKind.GtKeywordToken => Eval<int>(left) > Eval<int>(right),
                PunSyntaxKind.GteKeywordToken => Eval<int>(left) >= Eval<int>(right),
                _ => throw new Exception($"Unkown binary operator {binaryExpression.BinaryOperatorToken.SyntaxKind}")
            };
        }

        private object CalculateExpression(ReadIntExpressionSyntax readIntExpression)
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        }

        private object CalculateExpression(ReadLineExpressionSyntax readStringExpression)
        {
            return Console.ReadLine();
        }

        private object CalculateExpression(ReadBoolExpressionSyntax readBoolExpression)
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
        }

        private object CalculateExpression(RandomExpressionToken randomExpression)
        {
            return _random.Next(CalculateExpression<int>(randomExpression.CeilingExpression));
        }
    }
}
