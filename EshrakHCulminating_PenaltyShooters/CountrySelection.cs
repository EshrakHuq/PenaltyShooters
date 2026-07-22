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
    public partial class CountrySelection : Form
    {

        public CountrySelection()
        {
            InitializeComponent();
        }

        private void pcbBack_Click(object sender, EventArgs e)
        {
            MainMenu frmMainMenu = new MainMenu();
            frmMainMenu.Show();
            this.Hide();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (Program.strPlayerCountry != "")
            {
                Game frmGame = new Game();
                frmGame.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Select a country (click the flag)");
            }

        }

        private void btnArgentina_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Argentina";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnBrazil_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Brazil";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnCanada_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Canada";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnCroatia_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Croatia";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnEngland_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "England";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnFrance_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "France";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnGermany_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Germany";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnItaly_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Italy";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnSouthKorea_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "South Korea";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnMorocco_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Morocco";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnPortugal_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Portugal";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void btnSpain_Click(object sender, EventArgs e)
        {
            Program.strPlayerCountry = "Spain";
            lblSelected.Text = "Selected Country: " + Program.strPlayerCountry;
        }

        private void CountrySelection_Load(object sender, EventArgs e)
        {
            lblSelected.Text = "Click the flag to select a country";
        }
    }
}
