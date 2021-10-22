using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.OptimizedClosure
{
    class PunEvalOptimizedClosure
    {
        readonly object[] _parameters;
        readonly PunSyntax _pun;

        public PunEvalOptimizedClosure(PunSyntax pun, params object[] parameters)
        {
            _parameters = parameters;
            _pun = pun;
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

        //private StatementClosure RunStatement(ElseOptionSyntax stmt) => RunStatement((dynamic)stmt);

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

        private ExpressionClosure CalculateExpression(ExpressionSyntax exp)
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

        private ExpressionClosure CalculateExpression(LiteralExpressionSyntax literal) =>
            new LiteralExpressionClosure(literal.literalToken.Value!);

        private ExpressionClosure CalculateExpression(IdentifierExpressionSyntax identifier) =>
            new IdentifierExpressionClosure(identifier.IdentifierToken.Text);

        private ExpressionClosure CalculateExpression(BracketExpressionSyntax bracketExpression)
        {
            return CalculateExpression(bracketExpression.InnerExpression);
        }

        private ExpressionClosure CalculateExpression(UnaryExpressionSyntax unaryExpression)
        {
            var parameter = CalculateExpression(unaryExpression.ParameterExpression);

            return new UnaryExpressionClosure(unaryExpression.UnaryOperatorToken.SyntaxKind, parameter);
        }

        private ExpressionClosure CalculateExpression(BinaryExpressionSyntax binaryExpression)
        {
            //Func<EvalState, T> Eval<T>(ExpressionSyntax e) => CalculateExpression<T>(e);

            var left = CalculateExpression(binaryExpression.FirstParameterExpression);
            var right = CalculateExpression(binaryExpression.SecondParameterExpression);

            return new BinaryExpressionClosure(binaryExpression.BinaryOperatorToken.SyntaxKind, left, right);
        }

        private ExpressionClosure CalculateExpression(ReadIntExpressionSyntax readIntExpression) =>
            new ReadIntExpressionClosure();

        private ExpressionClosure CalculateExpression(ReadLineExpressionSyntax readStringExpression) =>
            new ReadLineExpressionClosure();

        private ExpressionClosure CalculateExpression(ReadBoolExpressionSyntax readBoolExpression) =>
            new ReadBoolExpressionClosure();

        private ExpressionClosure CalculateExpression(RandomExpressionToken randomExpression)
        {
            var ceiling = CalculateExpression(randomExpression.CeilingExpression);

            return new RandomExpressionClosure(ceiling);
        }
    }
}
