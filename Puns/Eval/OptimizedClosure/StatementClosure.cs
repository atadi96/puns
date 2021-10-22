using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.OptimizedClosure
{
    abstract record StatementClosure
    {
        public abstract void Execute(EvalState evalState);
    }

    sealed record ForStatementClosure(
        string Identifier,
        ExpressionClosure StartExpression,
        ExpressionClosure EndExpression,
        StatementClosure LoopBodyStatement
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState)
        {
            if (evalState.GetVariable(Identifier) is object)
            {
                throw new Exception($"Variable '{Identifier}' is already taken.");
            }

            var current = StartExpression.Evaluate<int>(evalState);
            var ceiling = EndExpression.Evaluate<int>(evalState);

            while (current <= ceiling)
            {
                evalState.SetVariable(Identifier, current);
                LoopBodyStatement.Execute(evalState);
                current++;
            }
            evalState.RemoveVariable(Identifier);
        }
    }

    sealed record BlockStatementClosure(StatementClosure[] Body)
        : StatementClosure()
    {
        public override void Execute(EvalState evalState)
        {
            for (int i = 0; i < Body.Length; i++)
            {
                Body[i].Execute(evalState);
            }
        }
    }

    sealed record IfStatementClosure(
        ExpressionClosure ConditionExpression,
        StatementClosure SuccessBranchStatement,
        StatementClosure? ElseOptionStatement
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState)
        {
            if (ConditionExpression.Evaluate<bool>(evalState))
            {
                SuccessBranchStatement.Execute(evalState);
            }
            else if (ElseOptionStatement is StatementClosure elseBranch)
            {
                elseBranch.Execute(evalState);
            }
        }
    }

    sealed record NothingStatementClosure() : StatementClosure()
    {
        public override void Execute(EvalState evalState)
        {
        }
    }

    sealed record WhileStatementClosure(
        ExpressionClosure ConditionExpression,
        StatementClosure LoopBodyStatement
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState)
        {
            while (ConditionExpression.Evaluate<bool>(evalState))
            {
                LoopBodyStatement.Execute(evalState);
            }
        }
    }

    sealed record WriteStatementClosure(
        ExpressionClosure Expression
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState) =>
            Console.Write(
                Expression.Evaluate(evalState) switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    var parameter => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
                );
    }

    sealed record WriteLineStatementClosure(
        ExpressionClosure Expression
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState) =>
            Console.WriteLine(
                Expression.Evaluate(evalState) switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    var parameter => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
                );
    }

    sealed record LetStatementClosure(
        string Identifier,
        ExpressionClosure Expression
        ) : StatementClosure()
    {
        public override void Execute(EvalState evalState) =>
            evalState.SetVariable(Identifier, Expression.Evaluate(evalState));
    }
}
