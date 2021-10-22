using System;
using System.Collections.Generic;
using System.Text;

namespace Puns.Syntax
{
    public class CommonSense
    {
        public static PunSyntaxKind? ParseKeywordSyntaxKind(string identifier)
        {
            foreach (PunSyntaxKind keyword in Enum.GetValues(typeof(PunSyntaxKind)))
            {
                if (keyword.ToString().ToLower() == identifier.ToLower() + "keywordtoken")
                {
                    return keyword;
                }
            }
            return null;
        }
    }
}
