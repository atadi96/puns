using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.ByteCode
{
    class ByteCodeEval
    {
    }

    class ByteCodeProgram
    {
        private readonly int[] _code;
        private int _pc;
        private OptimizedClosure.EvalState _evalState;
        private readonly Stack<object> _stack;


        private int RandomExpression(int ceiling) => _evalState.Random.Next(ceiling);

        private static string ReadLineExpression() => Console.ReadLine();

        private static bool ReadBoolExpression()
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

        private static int ReadIntExpression()
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        }
    }

    static class ByteCode
    {
        public const int RandomExpression = 10;
        public const int ReadLineExpression = 20;
        public const int ReadBoolExpression = 30;
        public const int ReadIntExpression = 40;
        public const int BinaryExpression = 50;
        public const int UnaryExpression = 60;
        public const int IdentifierExpression = 70;
        public const int LiteralExpression = 80;
        public const int LetStatement = 200;
        public const int WriteLineStatement = 210;
        public const int WriteStatement = 220;
        public const int JmpRel= 300;
        public const int JmpRelIf = 310;
    }
}
