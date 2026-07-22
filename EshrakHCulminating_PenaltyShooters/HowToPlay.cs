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
    public partial class HowToPlay : Form
    {
        public HowToPlay()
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
    }
}
