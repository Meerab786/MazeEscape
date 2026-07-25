using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeEscape.UI
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }
        private void btnPlay_Click(object sender, EventArgs e)
        {
            this.Hide();
            GameForm gameForm = new GameForm();
            gameForm.FormClosed += (s, args) => this.Show();
            gameForm.Show();
        }
        private void btnObjectives_Click(object sender, EventArgs e)
        {
            pnlMenu.Visible = false;
            pnlObjectives.Visible = true;
        }
        private void btnControls_Click(object sender, EventArgs e)
        {
            pnlMenu.Visible = false;
            pnlControls.Visible = true;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            pnlObjectives.Visible = false;
            pnlMenu.Visible = true;
        }
        private void btnControlBack_Click(object sender, EventArgs e)
        {
            pnlControls.Visible = false;
            pnlMenu.Visible = true;
        }
    }
}
