using System;
using System.Collections.Generic;
using System.Text;

namespace Puns.Syntax
{
    abstract record StatementSyntax(PunSyntaxKind SyntaxKind) : PunSyntaxNode(SyntaxKind);

    sealed record ForStatementSyntax(
        PunSyntaxToken ForToken,
        PunSyntaxToken LoopVariableIdentifier,
        PunSyntaxToken FromToken,
        ExpressionSyntax StartExpression,
        PunSyntaxToken ToToken,
        ExpressionSyntax EndExpression,
        StatementSyntax LoopBodyStatement 
        ) : StatementSyntax(PunSyntaxKind.ForStatementSyntax);

    sealed record BlockStatementSyntax(IReadOnlyCollection<StatementSyntax> Body)
        : StatementSyntax(PunSyntaxKind.BlockStatementSyntax);

    abstract record ElseOptionSyntax(PunSyntaxKind SyntaxKind) : StatementSyntax(SyntaxKind);

    sealed record IfStatementSyntax(
        PunSyntaxToken IfToken,
        ExpressionSyntax ConditionExpression,
        PunSyntaxToken ThenToken,
        StatementSyntax SuccessBranchStatement,
        ElseOptionSyntax? ElseOptionStatement
        ) : StatementSyntax(PunSyntaxKind.IfStatementSyntax);

    sealed record ElseStatementSyntax(
        PunSyntaxToken ElseToken,
        StatementSyntax SuccessBranchStatement,
        PunSyntaxToken ElseIfToken
        ) : ElseOptionSyntax(PunSyntaxKind.ElseStatementSyntax);

    sealed record ElseIfStatementSyntax(
        PunSyntaxToken ElseIfToken,
        ExpressionSyntax ConditionExpression,
        PunSyntaxToken ThenToken,
        StatementSyntax SuccessBranchStatement,
        ElseOptionSyntax? ElseOptionSyntax
        ) : ElseOptionSyntax(PunSyntaxKind.ElseIfStatementSyntax);

    sealed record NothingStatementSyntax(
        PunSyntaxToken NothingToken
        ) : StatementSyntax(PunSyntaxKind.NothingStatementSyntax);

    sealed record WhileStatementSyntax(
        PunSyntaxToken WhileToken,
        ExpressionSyntax ConditionExpression,
        StatementSyntax LoopBodyStatement
        ) : StatementSyntax(PunSyntaxKind.WhileStatementSyntax);

    sealed record WriteStatementSyntax(
        PunSyntaxToken WriteToken,
        ExpressionSyntax Expression
        ) : StatementSyntax(PunSyntaxKind.WriteStatementSyntax);

    sealed record WriteLineStatementSyntax(
        PunSyntaxToken WriteLineToken,
        ExpressionSyntax Expression
        ) : StatementSyntax(PunSyntaxKind.WriteLineStatementSyntax);

    sealed record LetStatementSyntax(
        PunSyntaxToken LetToken,
        PunSyntaxToken IdentifierToken,
        ExpressionSyntax Expression
        ) : StatementSyntax(PunSyntaxKind.LetStatementSyntax);
}
