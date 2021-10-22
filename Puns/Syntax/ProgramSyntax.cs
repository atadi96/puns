using System.Collections.Generic;

namespace Puns.Syntax
{
    sealed record PunSyntax(IEnumerable<StatementSyntax> Statements)
        : PunSyntaxNode(PunSyntaxKind.PunSyntax);
}