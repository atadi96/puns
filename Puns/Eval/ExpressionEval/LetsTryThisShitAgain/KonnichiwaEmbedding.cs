using System;
using System.Collections.Generic;
namespace Puns.Eval.ExpressionEval.LetsTryThisShitAgain
{
    public static class KonnichiwaEmbedding
    {
        public static EvalStateWithInference CreateEvalState(object[] parameters) => new EvalStateWithInference(parameters);


        public static bool ReadBool()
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

        public static int ReadInt()
        {
            int result;
            for (string line = Console.ReadLine() ?? ""; !int.TryParse(line, out result); line = Console.ReadLine())
            {
                System.Console.WriteLine("Nem sikerült számot beolvasni, próbáld újra.");
            }
            return result;
        }

        public static T TypeError<T>(object result)
        {
            throw new Exception($"Expected {typeof(T)}, but actual expression was {result?.GetType()?.Name ?? "null"}");
        }

        public static string ToString(string s) => s;

        public static string ToString(int i) => i.ToString();

        public static string ToString(bool b) =>
            b ? "true" : "false";

        public static string ToString(object o) =>
            o switch
            {
                int i => i.ToString(),
                true => "true",
                false => "false",
                string s => s,
                var parameter => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
            };

        public static string Concat(string s, string t) => $"{s}{t}";

        public static void WriteLine(int expression) => Console.WriteLine(expression.ToString());

        public static void WriteLine(bool expression) => Console.WriteLine(expression ? "true" : "false");

        public static void WriteLine(string s) => Console.WriteLine(s);

        public static void WriteLine(object expression)
        {
            Console.WriteLine(
                expression switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    var parameter => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
                );
        }

        public static void Write(int expression) => Console.Write(expression.ToString());

        public static void Write(bool expression) => Console.Write(expression ? "true" : "false");

        public static void Write(string s) => Console.Write(s);

        public static void Write(object expression)
        {
            Console.Write(
                expression switch
                {
                    int i => i.ToString(),
                    true => "true",
                    false => "false",
                    string s => s,
                    var parameter => throw new Exception($"Unhandled variable type {parameter?.GetType()?.Name ?? "null"}")
                }
                );
        }

        public static int Random(EvalStateWithInference evalState, int ceiling) => evalState.Random.Next(ceiling);

        public static object GetVariable(EvalStateWithInference evalState, string name) => evalState.GetVariable(name);

        public static void SetVariable(EvalStateWithInference evalState, string name, object value) => evalState.SetVariable(name, value);

        public static int GetIntVariable(EvalStateWithInference evalState, string name) => evalState.GetIntVariable(name);

        public static void SetIntVariable(EvalStateWithInference evalState, string name, int value) => evalState.SetIntVariable(name, value);

        public static bool GetBoolVariable(EvalStateWithInference evalState, string name) => evalState.GetBoolVariable(name);

        public static void SetBoolVariable(EvalStateWithInference evalState, string name, bool value) => evalState.SetBoolVariable(name, value);

        public static string GetStringVariable(EvalStateWithInference evalState, string name) => evalState.GetStringVariable(name);

        public static void SetStringVariable(EvalStateWithInference evalState, string name, string value) => evalState.SetStringVariable(value, name);

        public static bool IsEqual(object left, object right) =>
            left.GetType() == right.GetType()
                ? left.Equals(right)
                : throw new Exception($"Left type ({left.GetType().Name}) didn't match right type ({right.GetType().Name}).");

    }
}
