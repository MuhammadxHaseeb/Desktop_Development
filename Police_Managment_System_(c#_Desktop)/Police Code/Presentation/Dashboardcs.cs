using System;
using Policetutor.Buisness;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Policetutor
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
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

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Criminals criminals = new Criminals();
            criminals.Show();
            this.Hide();
        }

        private void btnCase_Click(object sender, EventArgs e)
        {
            Cases cases = new Cases();
            cases.Show();
            this.Hide();
        }

        private void btnCharge_Click(object sender, EventArgs e)
        {
            Charges charges = new Charges();
            charges.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void flowpnlDashboard1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlCase3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtCaseCode_TextChanged(object sender, EventArgs e)
        {
        }
       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Connnection.TotalOfficers();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Connnection.TotalCriminals();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            txtuser.Text = Login.loggeduser;

            txtCaseCode.Text =Connnection.TotalCases();
            textBox1.Text =Connnection.TotalOfficers();
            textBox2.Text =Connnection.TotalCriminals();
            
        }
    }
}
