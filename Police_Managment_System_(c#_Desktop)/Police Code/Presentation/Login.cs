using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Policetutor
{
    public partial class Login : Form
    {
        public static string loggeduser = "";
        public Login()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(cmbLogin.SelectedIndex==-1)
            {
                MessageBox.Show("Select a Role!");
            }
            else if(cmbLogin.SelectedIndex==0)
            {
                if (txtUserName.Text == "" || txtPassword.Text == "")
                {
                    MessageBox.Show("Enter Both Admin Name and Password");
                }
                else if (txtUserName.Text == "Admin" && txtPassword.Text == "Password")
                {
                    loggeduser = txtUserName.Text;
                    MessageBox.Show("Welcome to the System");
                    Polices polices = new Polices();
                    polices.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Invalid UserName or Password");
                    txtUserName.Clear();
                    txtPassword.Clear();
                }
            }
            else
            {
                if(Connnection.ValidateUser(txtUserName.Text,txtPassword.Text))
                {
                    loggeduser =txtUserName.Text;
                    MessageBox.Show("Welcome to the System");
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid UserName or Password");
                    txtUserName.Clear();
                    txtPassword.Clear();

                }

            }
        }
    }
}
