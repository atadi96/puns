using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace Puns.Syntax
{
    //Let_input_ReadLine_Print_input_For_n_from_1_to_ReadInt_do_Print_input_done
    class PunParser
    {
        PunSyntaxToken[] _tokens;
        int _position;

        public PunParser(string pun)
        {
            var tokens = new List<PunSyntaxToken>();
            var lexer = new PunLexer(pun);
            PunSyntaxToken token;

            do
            {
                token = lexer.Lex();
                if (token.SyntaxKind != PunSyntaxKind.WhiteSpaceToken)
                {
                    tokens.Add(token);
                }
            } while (token.SyntaxKind != PunSyntaxKind.EndOfFileToken);

            _position = 0;
            _tokens = tokens.ToArray();
        }
        private PunSyntaxToken Peek(int offset)
        {
            var index = _position + offset;
            if (index >= _tokens.Length)
                return _tokens[_tokens.Length - 1];

            return _tokens[index];
        }

        private PunSyntaxToken Current => Peek(0);

        private PunSyntaxToken NextToken()
        {
            var current = Current;
            _position++;
            return current;
        }

        private T SyntaxError<T>(string text)
        {
            var syntaxError =
                   _tokens
                   .Skip(_position - 5)
                   .Take(6)
                   .Select(token => token.Text)
                   .Aggregate(
                       new StringBuilder(),
                       (sb, text) => sb.Length == 0 ? sb.Append(text) : sb.Append("_").Append(text)
                   ).ToString();
            throw new Exception($"{text}{Environment.NewLine}{syntaxError}");
        }

        private PunSyntaxToken MatchToken(PunSyntaxKind kind)
        {
            if (Current.SyntaxKind == kind)
                return NextToken();

            return SyntaxError<PunSyntaxToken>($"ERROR: Unexpected token <{Current.SyntaxKind}>, expected <{kind}>");
        }

        public PunSyntax Parse()
        {
            List<StatementSyntax> stmt = new() { ParseStatement() };
            
            while(Current.SyntaxKind != PunSyntaxKind.EndOfFileToken)
            {
                stmt.Add(ParseStatement());
            }

            MatchToken(PunSyntaxKind.EndOfFileToken);
            return new PunSyntax(stmt);
        }

        private StatementSyntax ParseStatement()
        {
            switch (Current.SyntaxKind)
            {
                case PunSyntaxKind.DoKeywordToken:
                    var doToken = NextToken();
                    var stmt = new List<StatementSyntax>();
                    while(Current.SyntaxKind != PunSyntaxKind.DoneKeywordToken)
                    {
                        stmt.Add(ParseStatement());
                    }
                    var doneToken = NextToken();
                    return new BlockStatementSyntax(stmt);
                case PunSyntaxKind.ForKeywordToken:
                    var forKeyword = NextToken();
                    var identifier = MatchToken(PunSyntaxKind.IdentifierToken);
                    var fromToken = MatchToken(PunSyntaxKind.FromKeywordToken);
                    var startExpression = ParseExpression();
                    var toToken = MatchToken(PunSyntaxKind.ToKeywordToken);
                    var endEndexpression = ParseExpression();
                    var body = ParseStatement();
                    return new ForStatementSyntax(forKeyword, identifier, fromToken, startExpression, toToken, endEndexpression, body);
                case PunSyntaxKind.WhileKeywordToken:
                    var whileToken = NextToken();
                    var whileCondition = ParseExpression();
                    var whileBody = ParseStatement();
                    return new WhileStatementSyntax(whileToken, whileCondition, whileBody);
                case PunSyntaxKind.WriteKeywordToken:
                    var writeToken = NextToken();
                    var writeExpression = ParseExpression();
                    return new WriteStatementSyntax(writeToken, writeExpression);
                case PunSyntaxKind.WriteLineKeywordToken:
                    var writeLineToken = NextToken();
                    var writeLineExpression = ParseExpression();
                    return new WriteLineStatementSyntax(writeLineToken, writeLineExpression);
                case PunSyntaxKind.LetKeywordToken:
                    var letKeyword = NextToken();
                    var letIdentifier = MatchToken(PunSyntaxKind.IdentifierToken);
                    var letExpression = ParseExpression();
                    return new LetStatementSyntax(letKeyword, letIdentifier, letExpression);
                case PunSyntaxKind.NothingKeywordToken:
                    var nothing = NextToken();
                    return new NothingStatementSyntax(nothing);
                case PunSyntaxKind.IfKeywordToken:
                    return ParseIfStatement();
                default:
                    return SyntaxError<StatementSyntax>($"Statement expected, found {Current.SyntaxKind}");
            }
        }

        private ExpressionSyntax ParseExpression()
        {
            switch (Current.SyntaxKind)
            {
                case PunSyntaxKind.FalseKeywordToken:
                case PunSyntaxKind.TrueKeywordToken:
                case PunSyntaxKind.IntegerLiteralToken:
                case PunSyntaxKind.StringLiteralToken:
                    return new LiteralExpressionSyntax(NextToken());
                case PunSyntaxKind.OpenBracesToken:
                    var openBracesToken = MatchToken(PunSyntaxKind.OpenBracesToken);
                    var bracesInnerExpression = ParseExpression();
                    var closeBracesToken = MatchToken(PunSyntaxKind.CloseBracesToken);
                    return new BracketExpressionSyntax(openBracesToken, bracesInnerExpression, closeBracesToken);
                case PunSyntaxKind.NotKeywordToken:
                    var notToken = MatchToken(PunSyntaxKind.NotKeywordToken);
                    var notExpression = ParseExpression();
                    return new UnaryExpressionSyntax(notToken, notExpression);
                case PunSyntaxKind.EqKeywordToken:
                case PunSyntaxKind.NqKeywordToken:
                case PunSyntaxKind.OrKeywordToken:
                case PunSyntaxKind.AndKeywordToken:
                case PunSyntaxKind.XorKeywordToken:
                case PunSyntaxKind.AddKeywordToken:
                case PunSyntaxKind.SubKeywordToken:
                case PunSyntaxKind.MulKeywordToken:
                case PunSyntaxKind.DivKeywordToken:
                case PunSyntaxKind.ModKeywordToken:
                case PunSyntaxKind.ConKeywordToken:
                case PunSyntaxKind.LtKeywordToken:
                case PunSyntaxKind.LteKeywordToken:
                case PunSyntaxKind.GtKeywordToken:
                case PunSyntaxKind.GteKeywordToken:
                    var operatorToken = NextToken();
                    var leftExpression = ParseExpression();
                    var rightExpression = ParseExpression();
                    return new BinaryExpressionSyntax(operatorToken, leftExpression, rightExpression);
                case PunSyntaxKind.ReadIntKeywordToken:
                    var readIntToken = NextToken();
                    return new ReadIntExpressionSyntax(readIntToken);
                case PunSyntaxKind.ReadBoolKeywordToken:
                    var readBoolToken = NextToken();
                    return new ReadBoolExpressionSyntax(readBoolToken);
                case PunSyntaxKind.ReadLineKeywordToken:
                    var readLineToken = NextToken();
                    return new ReadLineExpressionSyntax(readLineToken);
                case PunSyntaxKind.RandomKeywordToken:
                    var randomToken = NextToken();
                    var upperBound = ParseExpression();
                    return new RandomExpressionToken(randomToken, upperBound);
                case PunSyntaxKind.IdentifierToken:
                    var identifier = NextToken();
                    return new IdentifierExpressionSyntax(identifier);
                default:
                    return SyntaxError<ExpressionSyntax>($"Expression expected, got {Current.SyntaxKind}");
            }
        }

        private StatementSyntax ParseIfStatement()
        {
            var ifToken = MatchToken(PunSyntaxKind.IfKeywordToken);
            var condition = ParseExpression();
            var thenToken = MatchToken(PunSyntaxKind.ThenKeywordToken);
            var stmt = ParseStatement();
            var elseOption = ParseElseOptionSyntax();
            return new IfStatementSyntax(ifToken, condition, thenToken, stmt, elseOption);
        }

        private ElseOptionSyntax? ParseElseOptionSyntax()
        {
            if(Current.SyntaxKind == PunSyntaxKind.ElseKeywordToken)
            {
                var elseToken = MatchToken(PunSyntaxKind.ElseKeywordToken);
                var stmt = ParseStatement();
                var endIfToken = MatchToken(PunSyntaxKind.EndIfKeywordToken);
                return new ElseStatementSyntax(elseToken, stmt, endIfToken);
            }
            else if(Current.SyntaxKind == PunSyntaxKind.ElseIfKeywordToken)
            {
                var elseIfToken = MatchToken(PunSyntaxKind.ElseIfKeywordToken);
                var elseIfCondition = ParseExpression();
                var thenToken = MatchToken(PunSyntaxKind.ThenKeywordToken);
                var stmt = ParseStatement();
                var elseOptionSyntax = ParseElseOptionSyntax();
                return new ElseIfStatementSyntax(elseIfToken, elseIfCondition, thenToken, stmt, elseOptionSyntax);
            }
            else
            {
                return null;
            }
        }
    }
}
