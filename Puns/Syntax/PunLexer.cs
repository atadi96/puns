using System;
using System.Collections.Generic;
using System.Text;

namespace Puns.Syntax
{
    class PunLexer
    {
        private readonly string _text;
        private int _position;

        public PunLexer(string text)
        {
            _text = text;
            _position = 0;
        }

        private char Peek(int i)
        {
            int index = _position + i;
            if (index < _text.Length)
            {
                return _text[index];
            }
            else
            {
                return '\0';
            }
        }

        private char CurrentChar => Peek(0);

        private char NextChar => Peek(1);

        private bool IsEnglishLetter(char ch) => ('a' <= ch && ch <= 'z') || ('A' <= ch && ch <= 'Z');

        public PunSyntaxToken Lex()
        {
            if (char.IsDigit(CurrentChar))
            {
                int startIndex = _position;
                while (char.IsDigit(CurrentChar))
                {
                    ++_position;
                }

                string text = _text.Substring(startIndex, _position - startIndex);

                if (int.TryParse(text, out int value))
                {
                    return new PunSyntaxToken(PunSyntaxKind.IntegerLiteralToken, text, startIndex, value);
                }
                else
                {
                    throw new Exception("Ekkora számot nem értek szóviccben.");
                }
            }
            if (IsEnglishLetter(CurrentChar))
            {
                int startIndex = _position;
                while (IsEnglishLetter(CurrentChar) || char.IsDigit(CurrentChar))
                {
                    ++_position;
                }

                string text = _text.Substring(startIndex, _position - startIndex);

                var keyword = CommonSense.ParseKeywordSyntaxKind(text);

                switch (keyword)
                {
                    case PunSyntaxKind.TrueKeywordToken:
                        return new PunSyntaxToken(PunSyntaxKind.TrueKeywordToken, text, startIndex, true);
                    case PunSyntaxKind.FalseKeywordToken:
                        return new PunSyntaxToken(PunSyntaxKind.FalseKeywordToken, text, startIndex, false);
                    case PunSyntaxKind kw:
                        return new PunSyntaxToken(kw, text, startIndex, null);
                    default:
                        return new PunSyntaxToken(PunSyntaxKind.IdentifierToken, text, startIndex, null);
                }
            }
            if (CurrentChar == '_')
            {
                int startIndex = _position;
                while (CurrentChar == '_')
                {
                    ++_position;
                }

                string text = _text.Substring(startIndex, _position - startIndex);

                return new PunSyntaxToken(PunSyntaxKind.WhiteSpaceToken, text, startIndex, null);
            }
            switch (CurrentChar)
            {
                case 'Ͼ':
                    return new PunSyntaxToken(PunSyntaxKind.OpenBracesToken, "Ͼ", _position++, null);
                case 'Ͽ':
                    return new PunSyntaxToken(PunSyntaxKind.CloseBracesToken, "Ͽ", _position++, null);
                case 'ʹ':
                    int startIndex = _position++;
                    while (CurrentChar != 'ʹ' && CurrentChar != '\0')
                    {
                        ++_position;
                    }
                    if (CurrentChar == '\0')
                    {
                        throw new Exception("Elfelejtetted az idézet végét!");
                    }
                    else
                    {
                        ++_position;
                    }

                    string text = _text.Substring(startIndex, _position - startIndex);
                    string value = text.Substring(1, text.Length - 2);

                    return new PunSyntaxToken(PunSyntaxKind.StringLiteralToken, text, startIndex, value);
                case '\0':
                    return new PunSyntaxToken(PunSyntaxKind.EndOfFileToken, "\0", _position++, null);
                default:
                    break;
            }

            throw new Exception($"{CurrentChar}..? Ráharaptál a nyelvedre? {_position}");
        }
    }
}
