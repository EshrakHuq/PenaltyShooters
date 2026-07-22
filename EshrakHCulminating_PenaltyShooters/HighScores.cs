using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EshrakHCulminating_PenaltyShooters
{
    public partial class HighScores : Form
    {
        // Form Variable Declaration
        static int intTemp;
        static string strTemp;
        static string strOutput="";

        public HighScores()
        {
            InitializeComponent();
        }

        private void pcbExit_Click(object sender, EventArgs e)
        {
            // Back to main menu
            MainMenu frmMainMenu = new MainMenu();
            frmMainMenu.Show();
            this.Hide();
        }

        private void HighScores_Load(object sender, EventArgs e)
        {
            strOutput = "";

            // Bubble sorting the list
            for (int i=0; i < Program.strBoardNames.Length; i++)
            {
                for (int j=0; j < Program.strBoardNames.Length-1; j++)
                {
                    if (Program.intBoardScores[j]<Program.intBoardScores[j+1])
                    {
                        intTemp = Program.intBoardScores[j];
                        Program.intBoardScores[j] = Program.intBoardScores[j + 1];
                        Program.intBoardScores[j + 1] = intTemp;

                        strTemp = Program.strBoardNames[j];
                        Program.strBoardNames[j] = Program.strBoardNames[j + 1];
                        Program.strBoardNames[j + 1] = strTemp;
                    }
                }
            }


            if (Program.strBoardNames.Length >= 10)
            {
                // Top 10 scores being output
                for (int i = 0; i < 10; i++)
                {
                    strOutput = strOutput+ (i + 1) + ". " + Program.strBoardNames[i] + ": " + Program.intBoardScores[i]+"\n";
                }
            }

            else
            {
                // All of the items being outputted
                for (int i = 0; i < Program.strBoardNames.Length; i++)
                {
                    strOutput = strOutput+(i + 1) + ". " + Program.strBoardNames[i] + ": " + Program.intBoardScores[i]+"\n";
                }
            }
            // Updating the text on the form
            lblList.Text = strOutput;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Error catching
            try
            {
                // Setting up the file info
                FileInfo t = new FileInfo(this.txbFileName.Text + ".txt");
                StreamWriter Tex = t.CreateText();
                
                // Writing the output onto a txt file
                Tex.WriteLine(strOutput);

                // Saving it
                Tex.Close();

                // Output
                MessageBox.Show("Success! The file is in the debug folder");
            }

            catch (Exception ex)
            {
                // Show error
                MessageBox.Show(ex.Message);
            }
        }
    }
}
