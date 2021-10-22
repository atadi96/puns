using Puns.Eval.OptimizedClosure;
using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
/*
namespace Puns.Eval.ExpressionEval
{
    class PunEvalExpression
    {
        readonly object[] _parameters;
        readonly PunSyntax _pun;

        EvalState _evalState;

        public PunEvalExpression(PunSyntax pun, params object[] parameters)
        {
            _parameters = parameters;
            _pun = pun;
            _evalState = new EvalState(parameters);
        }

        public Action Tell()
        {
            var state = new EvalState(_parameters);

            var stmts = _pun.Statements.Select(RunStatement).ToArray();

            var closure = new BlockStatementClosure(stmts);

            return () => closure.Execute(state);
        }

        private StatementClosure RunStatement(StatementSyntax stmt)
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

        private StatementClosure RunStatement(ElseOptionSyntax stmt) => RunStatement((dynamic)stmt);

        private StatementClosure RunStatement(ForStatementSyntax forStatement)
        {
            var currentValueExpression = CalculateExpression(forStatement.StartExpression);
            var upperBoundExpression = CalculateExpression(forStatement.EndExpression);
            string identifier = forStatement.LoopVariableIdentifier.Text;
            var loopBodyStatement = RunStatement(forStatement.LoopBodyStatement);

            return new ForStatementClosure(identifier, currentValueExpression, upperBoundExpression, loopBodyStatement);
        }

        private StatementClosure RunStatement(WhileStatementSyntax whileStatement)
        {
            var condition = CalculateExpression(whileStatement.ConditionExpression);
            var body = RunStatement(whileStatement.LoopBodyStatement);

            return new WhileStatementClosure(condition, body);
        }

        private StatementClosure RunStatement(BlockStatementSyntax blockStatement)
        {
            var body = blockStatement.Body.Select(RunStatement).ToArray();

            return new BlockStatementClosure(body);
        }

        private StatementClosure RunStatement(IfStatementSyntax ifStatement)
        {
            var condition = CalculateExpression(ifStatement.ConditionExpression);
            var successBranch = RunStatement(ifStatement.SuccessBranchStatement);
            StatementClosure? elseBranch =
                ifStatement.ElseOptionStatement is ElseOptionSyntax elseOption
                    ? RunStatement(elseOption)
                    : null;

            return new IfStatementClosure(condition, successBranch, elseBranch);
        }

        private StatementClosure RunStatement(ElseStatementSyntax elseStatement)
        {
            // if we got here we know we have to execute it
            return RunStatement(elseStatement.SuccessBranchStatement);
        }

        private StatementClosure RunStatement(ElseIfStatementSyntax elseIfStatement)
        {
            var condition = CalculateExpression(elseIfStatement.ConditionExpression);
            var successBranch = RunStatement(elseIfStatement.SuccessBranchStatement);
            StatementClosure? elseBranch =
                elseIfStatement.ElseOptionSyntax is ElseOptionSyntax elseOption
                    ? RunStatement(elseOption)
                    : null;

            return new IfStatementClosure(condition, successBranch, elseBranch);
        }

        private StatementClosure RunStatement(NothingStatementSyntax _) => new NothingStatementClosure();

        private StatementClosure RunStatement(WriteStatementSyntax writeStatement)
        {
            var parameter = CalculateExpression(writeStatement.Expression);

            return new WriteStatementClosure(parameter);
        }

        private StatementClosure RunStatement(WriteLineStatementSyntax writeLineStatement)
        {
            var parameter = CalculateExpression(writeLineStatement.Expression);

            return new WriteLineStatementClosure(parameter);
        }

        private StatementClosure RunStatement(LetStatementSyntax letStatement)
        {
            var identifier = letStatement.IdentifierToken.Text;
            var value = CalculateExpression(letStatement.Expression);

            return new LetStatementClosure(identifier, value);
        }

        private Expression<Func<object>> CalculateExpression(ExpressionSyntax exp)
        {
            var result =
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

            return result;
        }

        private Expression<Func<object>> CalculateExpression(LiteralExpressionSyntax literal) =>
            () => literal.literalToken.Value!;

        private object UnknownIdentifier(string identifier) =>
            throw new Exception($"Nem emlékszem hogy mondtad volna már, hogy '{identifier}'");

        private Expression<Func<object>> CalculateExpression(IdentifierExpressionSyntax identifier) =>
            () => _evalState.GetVariable(identifier.IdentifierToken.Text) ?? UnknownIdentifier(identifier.IdentifierToken.Text);

        private Expression<Func<object>> CalculateExpression(BracketExpressionSyntax bracketExpression)
        {
            return CalculateExpression(bracketExpression.InnerExpression);
        }

        private Expression<Func<object>> CalculateExpression(UnaryExpressionSyntax unaryExpression)
        {
            var parameter = CalculateExpression(unaryExpression.ParameterExpression).Compile();

            return unaryExpression.UnaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.NotKeywordToken => () => !Cast<bool>(parameter()),
                var other => throw new Exception($"Unknown unary operator {other}")
            };
        }

        private static bool Eq(object x1, object x2) =>
            x1.GetType() == x2.GetType()
                ? x1.Equals(x2)
                : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).");

        private static bool Nq(object x1, object x2) =>
            x1.GetType() == x2.GetType()
                ? !x1.Equals(x2)
                : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).");

        private Expression<Func<object>> CalculateExpression(BinaryExpressionSyntax binaryExpression)
        {
            //Func<EvalState, T> Eval<T>(ExpressionSyntax e) => CalculateExpression<T>(e);

            var left = CalculateExpression(binaryExpression.FirstParameterExpression).Compile();
            var right = CalculateExpression(binaryExpression.SecondParameterExpression).Compile();

            return binaryExpression.BinaryOperatorToken.SyntaxKind switch
            {
                PunSyntaxKind.EqKeywordToken => () => Eq(left(), right()),
                PunSyntaxKind.NqKeywordToken => () => Nq(left(), right()),
                PunSyntaxKind.OrKeywordToken => () => Cast<bool>(left()) || Cast<bool>(right()),
                PunSyntaxKind.AndKeywordToken => () => Cast<bool>(left()) && Cast<bool>(right()),
                PunSyntaxKind.XorKeywordToken => () => Cast<bool>(left()) ^ Cast<bool>(right()),

                PunSyntaxKind.AddKeywordToken => () => Cast<int>(left()) + Cast<int>(right()),
                PunSyntaxKind.SubKeywordToken => () => Cast<int>(left()) - Cast<int>(right()),
                PunSyntaxKind.MulKeywordToken => () => Cast<int>(left()) * Cast<int>(right()),
                PunSyntaxKind.DivKeywordToken => () => Cast<int>(left()) / Cast<int>(right()),
                PunSyntaxKind.ModKeywordToken => () => Cast<int>(left()) % Cast<int>(right()),

                PunSyntaxKind.ConKeywordToken => () => $"{left()}{right()}",

                PunSyntaxKind.LtKeywordToken => () => Cast<int>(left()) < Cast<int>(right()),
                PunSyntaxKind.LteKeywordToken => () => Cast<int>(left()) <= Cast<int>(right()),
                PunSyntaxKind.GtKeywordToken => () => Cast<int>(left()) > Cast<int>(right()),
                PunSyntaxKind.GteKeywordToken => () => Cast<int>(left()) >= Cast<int>(right()),
                var op => throw new Exception($"Unkown binary operator {op}")
            };
        }

        private object ReadInt()
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        }

        private Expression<Func<object>> CalculateExpression(ReadIntExpressionSyntax readIntExpression) =>
            () => ReadInt();

        private Expression<Func<object>> CalculateExpression(ReadLineExpressionSyntax readStringExpression) =>
            () => Console.ReadLine();

        private object ReadBool()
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

        private Expression<Func<object>> CalculateExpression(ReadBoolExpressionSyntax readBoolExpression) =>
            () => ReadBool();

        private Expression<Func<object>> CalculateExpression(RandomExpressionToken randomExpression)
        {
            var ceiling = CalculateExpression(randomExpression.CeilingExpression).Compile();

            return () => _evalState.Random.Next(Cast<int>(ceiling()));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected static T Cast<T>(object o) =>
            o is T t
                ? t
                : throw new Exception($"Expected {typeof(T)}, but actual expression was {o?.GetType()?.Name ?? "null"}");
    }
}
*/