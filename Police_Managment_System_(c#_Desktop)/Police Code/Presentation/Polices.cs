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

namespace Policetutor
{
    public partial class Polices : Form
    {
        public Polices()
        {
            InitializeComponent();
        }

        private void pnlPolice3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCaseEdit_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || txtOfficerName.Text == "" || txtOfcrPassword.Text == "" || txtOfficerAddress.Text == "" || txtOfficerPhone.Text == "")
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

                string name = txtOfficerName.Text;
                string address = txtOfficerAddress.Text;
                string phone = txtOfficerPhone.Text;
                string designation = cmbOfficerDesg.Text;
                string password = txtOfcrPassword.Text;

                Police P1 = new Police(id,name, address, phone, designation, password);
                MessageBox.Show("Successfully Edited!");
                Connnection.UpdatePoliceRecordData(P1);
                ClearFields();
                dataGridView1.DataSource = Connnection.ShowPoliceRecordData();
               
            }
        }

        private void ClearFields()
        {
            cmbOfficerDesg.SelectedIndex = -1;
            txtOfficerName.Clear();
            txtOfficerAddress.Clear();
            txtOfficerPhone.Clear();
            txtOfcrPassword.Clear();
            textBox1.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || txtOfficerName.Text == "" || txtOfcrPassword.Text == "" || txtOfficerAddress.Text == "" || txtOfficerPhone.Text == "")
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

                if (id <= 0)
                {
                    MessageBox.Show("Please enter a valid positive ID.");
                    return;
                }

                string name = txtOfficerName.Text;
                string address = txtOfficerAddress.Text;
                string phone = txtOfficerPhone.Text;
                string designation = cmbOfficerDesg.Text;
                string password = txtOfcrPassword.Text;

                Police P1 = new Police(id, name, address, phone, designation, password);
                MessageBox.Show("Successfully Deleted!");
                Connnection.DeletePoliceRecordData(id);
                ClearFields();
                dataGridView1.DataSource = Connnection.ShowPoliceRecordData();
            }
        }

        //Record

        private void Polices_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Connnection.ShowPoliceRecordData();
            txtuser.Text = Login.loggeduser;


        }

        

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();
            txtOfficerName.Text = dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
            txtOfficerAddress.Text = dataGridView1.Rows[rowIndex].Cells[2].Value.ToString();
            txtOfficerPhone.Text = dataGridView1.Rows[rowIndex].Cells[3].Value.ToString();
            cmbOfficerDesg.Text = dataGridView1.Rows[rowIndex].Cells[4].Value.ToString();
            txtOfcrPassword.Text = dataGridView1.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();
            txtOfficerName.Text = dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
            txtOfficerAddress.Text = dataGridView1.Rows[rowIndex].Cells[2].Value.ToString();
            txtOfficerPhone.Text = dataGridView1.Rows[rowIndex].Cells[3].Value.ToString();
            cmbOfficerDesg.Text = dataGridView1.Rows[rowIndex].Cells[4].Value.ToString();
            txtOfcrPassword.Text = dataGridView1.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard d1 = new Dashboard();
            d1.Show();
            this.Hide();

        }

        private void btnCriminal_Click(object sender, EventArgs e)
        {
            Criminals c1 = new Criminals();
            c1.Show();
            this.Hide();
        }

        private void btnCase_Click(object sender, EventArgs e)
        {
            Cases c1 = new Cases();
            c1.Show();
            this.Hide();
        }

        private void btnCharge_Click(object sender, EventArgs e)
        {
            Charges ch1 = new Charges();
            ch1.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login l1=new Login();
            l1.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
            if (cmbOfficerDesg.SelectedIndex == -1)
            {
                MessageBox.Show("Select a Designation!");
            }
            else if (cmbOfficerDesg.SelectedIndex == 1)
            {
                    MessageBox.Show("Fill all the Fields!");

                

            }
            else if (txtOfficerName.Text == "" || txtOfcrPassword.Text == "" || txtOfficerAddress.Text == "" || txtOfficerPhone.Text == "")
            {
                MessageBox.Show("Fill all the Fields!");

            }
            else
            {
                string name = txtOfficerName.Text;
                string address = txtOfficerAddress.Text;
                string phone = txtOfficerPhone.Text;
                string designation = cmbOfficerDesg.Text;
                string password = txtOfcrPassword.Text;

                Police P1 = new Police(name, address, phone, designation, password);
                Connnection.InsertPoliceRecordData(P1);
                MessageBox.Show("Successfully Recoreded!");
                ClearFields();
                dataGridView1.DataSource = Connnection.ShowPoliceRecordData();

            }

        }

        private void lblPoliceOfcr_Click(object sender, EventArgs e)
        {

        }
    }
}
