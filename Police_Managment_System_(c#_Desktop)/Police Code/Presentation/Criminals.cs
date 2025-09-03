using System;
using Policetutor.Buisness;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Policetutor
{
    public partial class Criminals : Form
    {
        public Criminals()
        {
            InitializeComponent();
        }

        private void pnlPolice3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Criminals_Load(object sender, EventArgs e)
        {
            dgvCriminals.DataSource = Connnection.ShowCriminalData();
            txtuser.Text = Login.loggeduser;

        }

        private void btnCriminalRecord_Click(object sender, EventArgs e)
        {
            string name = txtCriminalName.Text;
            string address= txtCriminalAddress.Text;
            string activities= txtCriminalActivities.Text;

            
         if (txtCriminalName.Text == "" || txtCriminalAddress.Text == "" || txtCriminalActivities.Text == "" )
            {
                    MessageBox.Show("Fill all the Fields!");

            }
         else
            {
                Criminal C1 = new Criminal(name, address, activities);
                MessageBox.Show("Successfully Recorded!");
                Connnection.InsertCriminalRecordData(C1);
                ClearFields();
                dgvCriminals.DataSource = Connnection.ShowCriminalData();

            }
        }

        private void btnCriminalEdit_Click(object sender, EventArgs e)
        {
            if (txtCriminalName.Text == "" || txtCriminalAddress.Text == "" || txtCriminalActivities.Text == "")
            {
                MessageBox.Show("Select the ID!");
            }
            else
            {
                int id;
                if (!int.TryParse(textBox1.Text, out id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }

                string name = txtCriminalName.Text;
                string address = txtCriminalAddress.Text;
                string activities = txtCriminalActivities.Text;
                Criminal C1 = new Criminal(id,name, address, activities);
                MessageBox.Show("Successfully Edited!");
                Connnection.UpdateCriminalEditData(C1);
                ClearFields();
                dgvCriminals.DataSource = Connnection.ShowCriminalData();
            }

        }

        private void btnCriminalCancel_Click(object sender, EventArgs e)
        {
            if (txtCriminalName.Text == "" || txtCriminalAddress.Text == "" || txtCriminalActivities.Text == "")
            {
                MessageBox.Show("Select the ID!");
            }
            else
            {
                int id;
                if (!int.TryParse(textBox1.Text, out id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }

                string name = txtCriminalName.Text;
                string address = txtCriminalAddress.Text;
                string activities = txtCriminalActivities.Text;
                MessageBox.Show("Successfully Deleted!");
                Connnection.DeleteCriminalDeleteData(id);
                ClearFields();
                dgvCriminals.DataSource = Connnection.ShowCriminalData();
            }

        }

        private void dgvCriminals_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dgvCriminals.Rows[rowIndex].Cells[0].Value.ToString();
            txtCriminalName.Text = dgvCriminals.Rows[rowIndex].Cells[1].Value.ToString();
            txtCriminalAddress.Text = dgvCriminals.Rows[rowIndex].Cells[2].Value.ToString();
            txtCriminalActivities.Text = dgvCriminals.Rows[rowIndex].Cells[3].Value.ToString();

        }

        private void dgvCriminals_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dgvCriminals.Rows[rowIndex].Cells[0].Value.ToString();
            txtCriminalName.Text = dgvCriminals.Rows[rowIndex].Cells[1].Value.ToString();
            txtCriminalAddress.Text = dgvCriminals.Rows[rowIndex].Cells[2].Value.ToString();
            txtCriminalActivities.Text = dgvCriminals.Rows[rowIndex].Cells[3].Value.ToString();

        }

        public void ClearFields()
        {
            txtCriminalName.Clear();
            txtCriminalAddress.Clear();
            txtCriminalActivities.Clear();
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnCriminal_Click(object sender, EventArgs e)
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
    }
}
