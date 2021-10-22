using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.ExpressionEval.LetsTryThisShitAgain
{
    static class Tests
    {
        public static void WriteLine_ReadLine() { } // echo

        public static void WriteLine_ʹWhats_your_nameʹ() { }

        public static void TestsMain()
        {
            //Pun.TellExpression(WriteLine_ʹWhats_your_nameʹ)();
            //Pun.TellExpression(WriteLine_ReadLine)();
            //Pun.TellExpression(Comedian.Let_exit_False_While_Not_exit_Do_Let_secret_Random_100_WriteLine_ʹGondoltam_egy_számra_1_és_100_kozottʹ_WriteLine_ʹTaláld_kiʹ_Let_guess_ReadInt_Let_numGuesses_1_Let_guesses_Con_ʹʹ_guess_While_Nq_secret_guess_Do_Write_ʹNem_talált___Tippelj_ʹ_If_Lt_guess_secret_Then_WriteLine_ʹnagyobbatʹ_Else_WriteLine_ʹkisebbetʹ_EndIf_Let_numGuesses_Add_numGuesses_1_Let_guess_ReadInt_Let_guesses_Ͼ_Con_guesses_Ͼ_Con_ʹ__ʹ_guess_Ͽ_Ͽ_Done_WriteLine_Ͼ_Con_ʹNyertél___ʹ_Ͼ_Con_secret_ʹ___ʹ_Ͽ_Ͽ_WriteLine_Con_numGuesses_ʹ_tippből_találtad_kiʹ_Write_ʹEzek_voltak_a_tippek___ʹ_WriteLine_guesses_WriteLine_ʹʹ_WriteLine_ʹÚj_játék__i_nʹ_Let_exit_Not_ReadBool_Done_WriteLine_ʹViszlátʹ)();
            Pun.TellExpression(Comedian.WriteLine_2_WriteLine_3_Let_i_5_While_Lte_i_param0_Do_Let_half_Div_i_2_Let_divisor_3_While_And_Lte_divisor_half_Nq_0_Mod_i_divisor_Do_Let_divisor_Add_divisor_2_Done_If_Gt_divisor_half_Then_Do_Write_Con_i_ʹ_ʹ_Done_Let_i_Add_i_2_Done, 50_000)();
        }
    }
}
