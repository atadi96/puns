using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Puns
{
    class Comedian
    {
        private readonly string _text;
        private readonly Dictionary<string, object> _memory;

        public Comedian(string text, object[] parameters)
        {
            _text = text;
            _memory = new Dictionary<string, object>();
            for (int i = 0; i < parameters.Length; i++)
            {
                _memory.Add($"param{i}", parameters[i]);
            }
        }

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
        /*
            Let exit False
            While Not exit Do
                Let secret Random 100
                WriteLine ʹGondoltam_egy_számra_1_es_100_kozottʹ
                WriteLine ʹTaláld_kiʹ
                Let guess ReadInt
                Let numGuesses 1
                Let guesses Con ʹʹ guess
                While Nq secret guess Do
                    Write ʹNem_talált___Tippelj_ʹ
                    If Lt guess secret Then
                        WriteLine ʹnagyobbatʹ
                    Else
                        WriteLine ʹkisebbetʹ
                    EndIf
                    Let numGuesses Add numGuesses 1
                    Let guess ReadInt
                    Let guesses Ͼ Con guesses Ͼ Con ʹ__ʹ guess Ͽ Ͽ
                Done
                WriteLine Ͼ Con ʹNyertél___ʹ Ͼ Con secret ʹ___ʹ Ͽ Ͽ
                WriteLine Con numGuesses ʹ_tippbol_talaltad_kiʹ
                Write ʹEzek_voltak_a_tippek___ʹ
                WriteLine guesses
                WriteLine ʹʹ
                WriteLine ʹÚj_játék__i_nʹ
                Let exit Not ReadBool
            Done
            WriteLine ʹViszlatʹ
        */
        public static void Let_exit_False_While_Not_exit_Do_Let_secret_Random_100_WriteLine_ʹGondoltam_egy_számra_1_és_100_kozottʹ_WriteLine_ʹTaláld_kiʹ_Let_guess_ReadInt_Let_numGuesses_1_Let_guesses_Con_ʹʹ_guess_While_Nq_secret_guess_Do_Write_ʹNem_talált___Tippelj_ʹ_If_Lt_guess_secret_Then_WriteLine_ʹnagyobbatʹ_Else_WriteLine_ʹkisebbetʹ_EndIf_Let_numGuesses_Add_numGuesses_1_Let_guess_ReadInt_Let_guesses_Ͼ_Con_guesses_Ͼ_Con_ʹ__ʹ_guess_Ͽ_Ͽ_Done_WriteLine_Ͼ_Con_ʹNyertél___ʹ_Ͼ_Con_secret_ʹ___ʹ_Ͽ_Ͽ_WriteLine_Con_numGuesses_ʹ_tippből_találtad_kiʹ_Write_ʹEzek_voltak_a_tippek___ʹ_WriteLine_guesses_WriteLine_ʹʹ_WriteLine_ʹÚj_játék__i_nʹ_Let_exit_Not_ReadBool_Done_WriteLine_ʹViszlátʹ()
        {
            System.Console.WriteLine("Ez kell legyen a valaha leírt leghosszabb C# függvény név. LOL");
        }

        /*
        WriteLine 2
        WriteLine 3
        Let i 5
        Let limit Add param0 0
        While Lte i param0 Do
            Let half Div i 2
            Let divisor 3
            While And Lte divisor half Nq 0 Mod i divisor Do
                Let divisor Add divisor 2
            Done
            If Gt divisor half Then
            Do
                Write i
                Write ʹ_ʹ
            Done
            Let i Add i 2
        Done

        WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_i_Write_ʹ_ʹ_Done_Let_i_Add_i_2_Done

         */

        public static void WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done(int upper)
        {
            Console.WriteLine(2);
            Console.WriteLine(3);
            int i = 5;
            while (i < upper)
            {
                int half = i / 2;
                int divisor = 3;
                while (divisor <= half && i % divisor != 0)
                {
                    divisor += 2;
                }
                if (divisor > half)
                {
                    Console.Write(i);
                    //Console.Write(" ");
                }
                i += 2;
            }
        }

        public static void Let_i_5_Let_limit_Add_param0_0_While_Lte_i_limit_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Done_Let_i_Add_i_2_Done(int upper)
        {
            //Console.WriteLine(2);
            //Console.WriteLine(3);
            int i = 5;
            while (i < upper)
            {
                int half = i / 2;
                int divisor = 3;
                while (divisor <= half && i % divisor != 0)
                {
                    divisor += 2;
                }
                if (divisor > half)
                {
                    //Console.Write(i);
                    //Console.Write(" ");
                }
                i += 2;
            }
        }
    }
}
