using System;
using System.Windows.Forms;

namespace EshrakHCulminating_PenaltyShooters
{
    internal static class Program
    {
        // Global Variable Declaration

        public static string strPlayerName = "";
        public static int intPlayerScore = 0;
        public static int intOpponentScore = 0;
        public static int intWinStreak = 0;
        public static int intPlayerAttempts = 0;
        public static int intOpponentAttempts = 0;
        public static string strPlayerCountry = "";
        public static string strOpponentCountry = "";
        public static int intTargetX;
        public static int intTargetY;
        public static int intBallSpeed = 15;
        public static int intBallStartX;
        public static int intBallStartY;
        public static int intBallOriginalSize;
        public static string[] strBoardNames=new string[0];
        public static int[] intBoardScores = new int[0];

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenu());
        }
    }
}