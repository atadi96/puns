using System;
using System.Collections.Generic;
using System.Text;

namespace Puns.Syntax
{
    abstract record ExpressionSyntax(PunSyntaxKind SyntaxKind)
        : PunSyntaxNode(SyntaxKind);

    sealed record LiteralExpressionSyntax(PunSyntaxToken literalToken) : ExpressionSyntax(PunSyntaxKind.LiteralExpressionSyntax);

    sealed record IdentifierExpressionSyntax(PunSyntaxToken IdentifierToken)
        : ExpressionSyntax(PunSyntaxKind.IdentifierExpression);

    sealed record BracketExpressionSyntax(
        PunSyntaxToken OpeningBraceToken,
        ExpressionSyntax InnerExpression,
        PunSyntaxToken ClosingBraceToken
        ) : ExpressionSyntax(PunSyntaxKind.BracketExpressionSyntax);

    sealed record UnaryExpressionSyntax(
        PunSyntaxToken UnaryOperatorToken,
        ExpressionSyntax ParameterExpression
        ) : ExpressionSyntax(PunSyntaxKind.UnaryExpressionSyntax);

    sealed record BinaryExpressionSyntax(
        PunSyntaxToken BinaryOperatorToken,
        ExpressionSyntax FirstParameterExpression,
        ExpressionSyntax SecondParameterExpression
        ) : ExpressionSyntax(PunSyntaxKind.BinaryExpressionSyntax);

    sealed record ReadIntExpressionSyntax(PunSyntaxToken ReadIntSyntaxToken)
        : ExpressionSyntax(PunSyntaxKind.ReadIntExpressionSyntax);

    sealed record ReadBoolExpressionSyntax(PunSyntaxToken ReadBoolSyntaxToken)
        : ExpressionSyntax(PunSyntaxKind.ReadBoolExpressionSyntax);

    sealed record ReadLineExpressionSyntax(PunSyntaxToken ReadLineSyntaxToken)
        : ExpressionSyntax(PunSyntaxKind.ReadLineExpressionSyntax);

    sealed record RandomExpressionToken(
        PunSyntaxToken RandomToken,
        ExpressionSyntax CeilingExpression
        ) : ExpressionSyntax(PunSyntaxKind.RandomExpressionSyntax);
}
