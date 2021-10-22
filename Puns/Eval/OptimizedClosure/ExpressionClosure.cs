using Puns.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
namespace Puns.Eval.OptimizedClosure
{
    abstract record ExpressionClosure
    {
        public abstract object Evaluate(EvalState evalState);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected static T Cast<T>(object o) =>
            o is T t
                ? t
                : throw new Exception($"Expected {typeof(T)}, but actual expression was {o?.GetType()?.Name ?? "null"}");

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T Evaluate<T>(EvalState evalState) => Cast<T>(Evaluate(evalState));
    }

    sealed record LiteralExpressionClosure(object Literal) : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState) => Literal;
    }

    sealed record IdentifierExpressionClosure(string Identifier)
        : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState) => evalState.GetVariable(Identifier) ?? throw new Exception($"Nem emlékszem hogy mondtad volna már, hogy '{Identifier}'");
    }

    sealed record UnaryExpressionClosure(
        PunSyntaxKind UnaryOperator,
        ExpressionClosure ParameterExpression
        ) : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState) =>
            UnaryOperator switch
            {
                PunSyntaxKind.NotKeywordToken => !Cast<bool>(ParameterExpression.Evaluate(evalState)),
                var other => throw new Exception($"Unknown unary operator {other}")
            };
    }

    sealed record BinaryExpressionClosure(
        PunSyntaxKind BinaryOperator,
        ExpressionClosure FirstParameterExpression,
        ExpressionClosure SecondParameterExpression
        ) : ExpressionClosure()
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private T First<T>(EvalState evalState) => Cast<T>(FirstParameterExpression.Evaluate(evalState));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private T Second<T>(EvalState evalState) => Cast<T>(SecondParameterExpression.Evaluate(evalState));

        public override object Evaluate(EvalState evalState) =>
            BinaryOperator switch
            {
                PunSyntaxKind.EqKeywordToken => (object)(
                    First<object>(evalState) is object x1 &&
                    SecondParameterExpression.Evaluate(evalState) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )),
                PunSyntaxKind.NqKeywordToken => (object)(
                    First<object>(evalState) is object x1 &&
                    Second<object>(evalState) is object x2 &&
                    (x1.GetType() == x2.GetType()
                        ? !x1.Equals(x2)
                        : throw new Exception($"Left type ({x1.GetType().Name}) didn't match right type ({x2.GetType().Name}).")
                    )),
                PunSyntaxKind.OrKeywordToken => First<bool>(evalState) || Second<bool>(evalState),
                PunSyntaxKind.AndKeywordToken => First<bool>(evalState) && Second<bool>(evalState),
                PunSyntaxKind.XorKeywordToken => First<bool>(evalState) ^ Second<bool>(evalState),

                PunSyntaxKind.AddKeywordToken => First<int>(evalState) + Second<int>(evalState),
                PunSyntaxKind.SubKeywordToken => First<int>(evalState) - Second<int>(evalState),
                PunSyntaxKind.MulKeywordToken => First<int>(evalState) * Second<int>(evalState),
                PunSyntaxKind.DivKeywordToken => First<int>(evalState) / Second<int>(evalState),
                PunSyntaxKind.ModKeywordToken => First<int>(evalState) % Second<int>(evalState),

                PunSyntaxKind.ConKeywordToken => $"{First<object>(evalState)}{Second<object>(evalState)}",

                PunSyntaxKind.LtKeywordToken => First<int>(evalState) < Second<int>(evalState),
                PunSyntaxKind.LteKeywordToken => First<int>(evalState) <= Second<int>(evalState),
                PunSyntaxKind.GtKeywordToken => First<int>(evalState) > Second<int>(evalState),
                PunSyntaxKind.GteKeywordToken => First<int>(evalState) >= Second<int>(evalState),
                _ => throw new Exception($"Unkown binary operator {BinaryOperator}")
            };
    }

    sealed record ReadIntExpressionClosure()
        : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState)
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        }
    }

    sealed record ReadBoolExpressionClosure()
        : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState)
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
    }

    sealed record ReadLineExpressionClosure() : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState) => Console.ReadLine();
    }

    sealed record RandomExpressionClosure(ExpressionClosure CeilingExpression) : ExpressionClosure()
    {
        public override object Evaluate(EvalState evalState) => evalState.Random.Next(Cast<int>(CeilingExpression.Evaluate(evalState)));
    }
}
