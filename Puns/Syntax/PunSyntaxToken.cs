namespace Puns.Syntax
{
    public record PunSyntaxToken(PunSyntaxKind SyntaxKind, string Text, int Position, object? Value)
        : PunSyntaxNode(SyntaxKind);
}
