using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EshrakHCulminating_PenaltyShooters
{
    public partial class MainMenu : Form
    {

        public MainMenu()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (this.txbName.Text == "")
            {
                MessageBox.Show("Enter a name before playing");
            }

            else if (this.txbName.Text.Length >= 30)
            {
                MessageBox.Show("Keep your name below 30 characters");
            }

            else
            {
                Program.strPlayerName = txbName.Text;
                CountrySelection frmCountrySelection = new CountrySelection();
                frmCountrySelection.Show();
                this.Hide();
            }
        }

        private void btnHowToPlay_Click(object sender, EventArgs e)
        {
            HowToPlay frmHowToPlay = new HowToPlay();
            frmHowToPlay.Show();
            this.Hide();
        }

        private void btnHighScores_Click(object sender, EventArgs e)
        {
            HighScores frmHighScores = new HighScores();
            frmHighScores.Show();
            this.Hide();
        }
    }
}
