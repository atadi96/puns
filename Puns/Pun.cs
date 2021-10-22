using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Puns.Eval;
using Puns.Eval.OptimizedClosure;
using Puns.Syntax;

namespace Puns
{
    delegate void Param0();
    delegate void Param1<U>(U u);
    delegate void Param2<U, V>(U u, V v);
    delegate void Param3<A, B, C>(A a, B b, C c);
    delegate void Param4<A, B, C, D>(A a, B b, C c, D d);
    delegate void Param5<A, B, C, D, E>(A a, B b, C c, D d, E e);
    delegate void Param6<A, B, C, D, E, F>(A a, B b, C c, D d, E e, F f);
    delegate void Param7<A, B, C, D, E, F, G>(A a, B b, C c, D d, E e, F f, G g);
    delegate void Param8<A, B, C, D, E, F, G, H>(A a, B b, C c, D d, E e, F f, G g, H h);

    class Pun
    {
        public static void Tell(Param0 pun) =>
            Tell(pun.Method);
        public static void Tell<U>(Param1<U> pun, U u) =>
            Tell(pun.Method, u);
        public static void Tell<U,V>(Param2<U,V> pun, U u, V v) =>
            Tell(pun.Method, u, v);
        public static void Tell<A,B,C>(Param3<A,B,C> pun, A a, B b, C c) =>
            Tell(pun.Method, a, b, c);
        public static void Tell<A,B,C,D>(Param4<A,B,C,D> pun, A a, B b, C c, D d) =>
            Tell(pun.Method, a, b, c, d);
        public static void Tell<A,B,C,D,E>(Param5<A,B,C,D,E> pun, A a, B b, C c, D d, E e) =>
            Tell(pun.Method, a, b, c, d, e);
        public static void Tell<A,B,C,D,E,F>(Param6<A,B,C,D,E,F> pun, A a, B b, C c, D d, E e, F f) =>
            Tell(pun.Method, a, b, c, d, e, f);
        public static void Tell<A,B,C,D,E,F,G>(Param7<A,B,C,D,E,F,G> pun, A a, B b, C c, D d, E e, F f, G g) =>
            Tell(pun.Method, a, b, c, d, e, f, g);
        public static void Tell<A,B,C,D,E,F,G,H>(Param8<A,B,C,D,E,F,G,H> pun, A a, B b, C c, D d, E e, F f, G g, H h) =>
            Tell(pun.Method, a, b, c, d, e, f, g, h);

        static void Tell(System.Reflection.MethodInfo methodInfo, params object[] parameters)
        {
            PunParser parser = new PunParser(methodInfo.Name);
            var pun = parser.Parse();

            PunEval punEval = new PunEval(pun, parameters);
            punEval.Tell();
        }

        static void TellFast(System.Reflection.MethodInfo methodInfo, params object[] parameters)
        {
            PunParser parser = new PunParser(methodInfo.Name);
            var pun = parser.Parse();

            PunEvalNoDynamic punEval = new PunEvalNoDynamic(pun, parameters);
            punEval.Tell();
        }
        public static void TellFast<U>(Param1<U> pun, U u) =>
            TellFast(pun.Method, u);



        static Action TellFastClosure(System.Reflection.MethodInfo methodInfo, params object[] parameters)
        {
            PunParser parser = new PunParser(methodInfo.Name);
            var pun = parser.Parse();

            PunEvalClosure punEval = new PunEvalClosure(pun, parameters);
            return punEval.Tell();
        }
        public static Action TellFastClosure<U>(Param1<U> pun, U u) =>
            TellFastClosure(pun.Method, u);


        static Action TellFastOptimizedClosure(System.Reflection.MethodInfo methodInfo, params object[] parameters)
        {
            PunParser parser = new PunParser(methodInfo.Name);
            var pun = parser.Parse();

            PunEvalOptimizedClosure punEval = new PunEvalOptimizedClosure(pun, parameters);
            return punEval.Tell();
        }
        public static Action TellFastOptimizedClosure<U>(Param1<U> pun, U u) =>
            TellFastOptimizedClosure(pun.Method, u);

        public static Action TellExpression(Param0 pun, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            if (inference)
            {
                typeInference.Infer();
            }

            var punEval = new Eval.ExpressionEval.LetsTryThisShitAgain.Konnichiwa(punSyntax, typeInference);
            return punEval.Tell();
        }

        public static Action TellExpression<T>(Param1<T> pun, T param, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.LetsTryThisShitAgain.Konnichiwa(punSyntax, typeInference, param);
            return punEval.Tell();
        }

        public static Action TellExpressionLocal<T>(Param1<T> pun, T param, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.LetsTryThisShitAgain.KonnichiwaLocal(punSyntax, typeInference, param);
            return punEval.Tell();
        }

        public static Action TellCil(Param0 pun, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.CIL.Konbanwa(punSyntax, typeInference);
            return punEval.TellMethod();
        }

        public static Action TellCil<T>(Param1<T> pun, T param, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.CIL.Konbanwa(punSyntax, typeInference, param);
            return punEval.TellMethod();
        }

        public static Action TellCilLocal(Param0 pun, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.CIL.KonbanwaLocal(punSyntax, typeInference);
            return punEval.TellMethod();
        }

        public static Action TellCilLocal<T>(Param1<T> pun, T param, bool inference = false)
        {
            PunParser parser = new PunParser(pun.Method.Name);
            var punSyntax = parser.Parse();

            var typeInference = new Semantics.TypeInference(punSyntax);
            typeInference.Infer(types: inference);

            var punEval = new Eval.ExpressionEval.CIL.KonbanwaLocal(punSyntax, typeInference, param);
            return punEval.TellMethod();
        }
    }
}
