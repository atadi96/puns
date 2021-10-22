using System;
using System.Diagnostics;

namespace Puns
{
    class Program
    {
        /*
            WriteLine ʹWhats_your_nameʹ
            Let input ReadLine
            Write ʹHello_ʹ
            WriteLine input
            For n from param0 to param1
            do
                Write n 
                Write ʹ_ʹ
                WriteLine input
            done
        */
        static void WriteLine_ʹWhats_your_nameʹ_Let_input_ReadLine_Write_ʹHello_ʹ_WriteLine_input_For_n_from_param0_to_param1_do_Write_n_Write_ʹ_ʹ_WriteLine_input_done(int lower, int upper)
        {
            System.Console.WriteLine($"{lower}..{upper}");
        }
        /*
            WriteLine ʹWhats_your_nameʹ
            Let input ReadLine
            Write ʹHello_ʹ
            WriteLine input
            For n from param0 to param1
                WriteLine Ͼ Con n Ͼ Con ʹ_ʹ input Ͽ Ͽ
        */
        static void WriteLine_ʹWhats_your_nameʹ_Let_input_ReadLine_Write_ʹHello_ʹ_WriteLine_input_For_n_from_param0_to_param1_WriteLine_Ͼ_Con_n_ϾCon_ʹ_ʹ_inputϿϿ(int lower, int upper)
        {
            System.Console.WriteLine($"C# function body {lower}..{upper}");
        }

        static void TestPrimes()
        {
            Console.WriteLine("--- ORIGINAL");
            int upperLimit = 50_000;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done(upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);
            /*
            sw.Reset();
            Console.ReadLine();
            sw.Start();
            Pun.Tell(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_i_Done_Let_i_Add_i_2_Done, upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);
            */
            Console.WriteLine("--- TREEWALKING");
            sw.Reset();
            Console.ReadLine();
            sw.Start();
            Pun.TellFast(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done, upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);

            Console.WriteLine("--- CLOSURE");
            sw.Reset();
            Console.ReadLine();
            sw.Start();
            var pun = Pun.TellFastClosure(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done, upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"{sw.Elapsed} (compilation)");
            sw.Start();
            pun();
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);

            Console.WriteLine("--- OPTIMIZED CLOSURE");
            sw.Reset();
            Console.ReadLine();
            sw.Start();
            var punOptimized = Pun.TellFastOptimizedClosure(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done, upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"{sw.Elapsed} (compilation)");
            sw.Start();
            punOptimized();
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);

            Console.WriteLine("--- EXPRESSION");
            sw.Reset();
            Console.ReadLine();
            sw.Start();
            var punExpression = Pun.TellFastOptimizedClosure(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done, upperLimit);
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine($"{sw.Elapsed} (compilation)");
            sw.Start();
            punExpression();
            sw.Stop();
            Console.WriteLine();
            Console.WriteLine(sw.Elapsed);
        }

        static void TestPrimesNoText()
        {
            Stopwatch sw = new Stopwatch();
            int upperLimit = 500_000;
            Param1<int> testFunction = Comedian.Let_i_5_Let_limit_Add_param0_0_While_Lte_i_limit_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Done_Let_i_Add_i_2_Done;
            //testFunction = Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done;

            Test("--- ORIGINAL C#", (func, limit) => () => func(limit));

            //Test("--- TREEWALKING INTERPRETER", (func, limit) => () => Pun.TellFast(func, limit));

            //Test("--- CLOSURE via Func<>", Pun.TellFastClosure);

            //Test("--- OPTIMIZED CLOSURE via sealed", Pun.TellFastOptimizedClosure);

            //Test("--- EXPRESSION", (func, limit) => Pun.TellExpression(func, limit));

            //Test("--- EXPRESSION with variable type inference", (func, limit) => Pun.TellExpression(func, limit, inference: true));

            //Test("--- CIL", (func, limit) => Pun.TellCil(func, limit));

            //Test("--- CIL variable with type inference", (func, limit) => Pun.TellCil(func, limit, inference: true));

            Test("--- EXP. LOCAL", (func, limit) => Pun.TellExpressionLocal(func, limit));

            Test("--- EXP. LOCAL with variable type inference", (func, limit) => Pun.TellExpressionLocal(func, limit, inference: true));

            Test("--- CIL LOCAL", (func, limit) => Pun.TellCilLocal(func, limit));

            Test("--- CIL LOCAL variable with type inference", (func, limit) => Pun.TellCilLocal(func, limit, inference: true));

            void Test(string name, Func<Param1<int>, int, Action> compile)
            {
                Console.WriteLine(name);
                sw.Reset();
                //Console.ReadLine();
                compile(testFunction, 15)();

                sw.Start();
                var punExpressionMethod = compile(testFunction, upperLimit);
                sw.Stop();
                //Console.WriteLine($"Compilation: {sw.Elapsed}");

                punExpressionMethod();
                sw.Reset();
                sw.Start();
                punExpressionMethod();
                sw.Stop();

                Console.WriteLine($"Runtime:     {sw.Elapsed}");
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            System.Console.WriteLine(Method<int>());

            T? Method<T>() where T : struct => default(T?);

            TestPrimesNoText();
            //Eval.ExpressionEval.LetsTryThisShitAgain.Tests.TestsMain();
            //Eval.ExpressionEval.CIL.Tests.TestsMain();
            
            /*
            WriteLine_ʹWhats_your_nameʹ_Let_input_ReadLine_Write_ʹHello_ʹ_WriteLine_input_For_n_from_param0_to_param1_WriteLine_Ͼ_Con_n_ϾCon_ʹ_ʹ_inputϿϿ(5, 10);

            System.Console.WriteLine("Funcion name interpreted.");
            System.Console.WriteLine("");

            Pun.Tell(WriteLine_ʹWhats_your_nameʹ_Let_input_ReadLine_Write_ʹHello_ʹ_WriteLine_input_For_n_from_param0_to_param1_WriteLine_Ͼ_Con_n_ϾCon_ʹ_ʹ_inputϿϿ, 5, 10);
            

            
            System.Console.WriteLine();
            System.Console.WriteLine("Játszunk egyet!");
            Comedian.Let_exit_False_While_Not_exit_Do_Let_secret_Random_100_WriteLine_ʹGondoltam_egy_számra_1_és_100_kozottʹ_WriteLine_ʹTaláld_kiʹ_Let_guess_ReadInt_Let_numGuesses_1_Let_guesses_Con_ʹʹ_guess_While_Nq_secret_guess_Do_Write_ʹNem_talált___Tippelj_ʹ_If_Lt_guess_secret_Then_WriteLine_ʹnagyobbatʹ_Else_WriteLine_ʹkisebbetʹ_EndIf_Let_numGuesses_Add_numGuesses_1_Let_guess_ReadInt_Let_guesses_Ͼ_Con_guesses_Ͼ_Con_ʹ__ʹ_guess_Ͽ_Ͽ_Done_WriteLine_Ͼ_Con_ʹNyertél___ʹ_Ͼ_Con_secret_ʹ___ʹ_Ͽ_Ͽ_WriteLine_Con_numGuesses_ʹ_tippből_találtad_kiʹ_Write_ʹEzek_voltak_a_tippek___ʹ_WriteLine_guesses_WriteLine_ʹʹ_WriteLine_ʹÚj_játék__i_nʹ_Let_exit_Not_ReadBool_Done_WriteLine_ʹViszlátʹ();
            Pun.Tell(Comedian.Let_exit_False_While_Not_exit_Do_Let_secret_Random_100_WriteLine_ʹGondoltam_egy_számra_1_és_100_kozottʹ_WriteLine_ʹTaláld_kiʹ_Let_guess_ReadInt_Let_numGuesses_1_Let_guesses_Con_ʹʹ_guess_While_Nq_secret_guess_Do_Write_ʹNem_talált___Tippelj_ʹ_If_Lt_guess_secret_Then_WriteLine_ʹnagyobbatʹ_Else_WriteLine_ʹkisebbetʹ_EndIf_Let_numGuesses_Add_numGuesses_1_Let_guess_ReadInt_Let_guesses_Ͼ_Con_guesses_Ͼ_Con_ʹ__ʹ_guess_Ͽ_Ͽ_Done_WriteLine_Ͼ_Con_ʹNyertél___ʹ_Ͼ_Con_secret_ʹ___ʹ_Ͽ_Ͽ_WriteLine_Con_numGuesses_ʹ_tippből_találtad_kiʹ_Write_ʹEzek_voltak_a_tippek___ʹ_WriteLine_guesses_WriteLine_ʹʹ_WriteLine_ʹÚj_játék__i_nʹ_Let_exit_Not_ReadBool_Done_WriteLine_ʹViszlátʹ);
            */
        }
    }
}
