using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Policetutor.Presentation
{
    public partial class Equipment : Form
    {
        public Equipment()
        {
            InitializeComponent();
        }

        private void pnlCase3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOfcr_Click(object sender, EventArgs e)
        {
            if (txtuser.Text == "Admin")
            {
                Polices polices = new Polices();
                polices.Show();
                this.Hide();
            }
            else
                MessageBox.Show("Not Authorized!");
        }
    }
}
