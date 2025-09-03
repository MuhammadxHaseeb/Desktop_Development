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
    public partial class Charges : Form
    {
        public Charges()
        {
            InitializeComponent();
            GetCases();
            GetOfficers();
        }

        private void Charges_Load(object sender, EventArgs e)
        {
            dgvCharge.DataSource = Connnection.ShowChargeData();
            txtuser.Text = Login.loggeduser;
        }

        private void btnChargesRecord_Click(object sender, EventArgs e)
        {
            

            if(txtChargesCaseHeading.Text == "" || txtChargesChargeSheet.Text == "" || txtChargesRemarks.Text == "" )
            {
                MessageBox.Show("Fill all the fields!");

                return;
            }
            else
            {
                int caId = int.Parse(cmbCaseCode.Text);
                string heading = txtChargesCaseHeading.Text;
                string sheet = txtChargesChargeSheet.Text;
                string remarks = txtChargesRemarks.Text;
                int polcode = int.Parse(cmbpolcode.Text);

                
                Charge Ch1 = new Charge(caId, heading, sheet, remarks, polcode);
                MessageBox.Show("Successfully Recorded!");
                Connnection.InsertChargeRecordData(Ch1);
                dgvCharge.DataSource = Connnection.ShowChargeData();
                ClearFields();
                dgvCharge.DataSource = Connnection.ShowChargeData();
            }
        }
        public void ClearFields()
        {
            txtChargesCaseHeading.Clear();
            txtChargesChargeSheet.Clear();
            txtChargesRemarks.Clear();
        }
        private void pnlCase3_Paint(object sender, PaintEventArgs e)
        {

        }

        public void GetOfficers()
        {

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-FTB6IF4;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False");
            string query = "Select * From PolicesTbl";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("EnpCode", typeof(int));
            dt.Load(Rdr);
            cmbpolcode.ValueMember = "EmpCode";
            cmbpolcode.DataSource = dt;
            con.Close();
        }
        public void GetCases()
        {

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-FTB6IF4;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False");
            string query = "Select * From CaseTbl";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CNum", typeof(int));
            dt.Load(Rdr);
            cmbCaseCode.ValueMember = "CNum";
            cmbCaseCode.DataSource = dt;
            con.Close();
        }

        private void cmbCharges_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnChargesEdit_Click(object sender, EventArgs e)
        {

            if (txtChargesCaseHeading.Text == "" || txtChargesChargeSheet.Text == "" || txtChargesRemarks.Text == "")
            {
                MessageBox.Show("Select the ID!");

                return;
            }
            else
            {
                int id = int.Parse(textBox1.Text);
                int caId = int.Parse(cmbCaseCode.Text);
                string heading = txtChargesCaseHeading.Text;
                string sheet = txtChargesChargeSheet.Text;
                string remarks = txtChargesRemarks.Text;
                int polcode = int.Parse(cmbpolcode.Text);


                Charge Ch1 = new Charge(id,caId, heading, sheet, remarks, polcode);
                MessageBox.Show("Successfully Edited!");
                ClearFields();
                Connnection.UpdateChargeRecordData(Ch1);
                dgvCharge.DataSource = Connnection.ShowChargeData();
                dgvCharge.DataSource = Connnection.ShowChargeData();
            }
        }

        private void dvgCharge_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dgvCharge.Rows[rowIndex].Cells[0].Value.ToString();
            cmbCaseCode.Text = dgvCharge.Rows[rowIndex].Cells[1].Value.ToString();
            txtChargesCaseHeading.Text = dgvCharge.Rows[rowIndex].Cells[2].Value.ToString();
            txtChargesChargeSheet.Text = dgvCharge.Rows[rowIndex].Cells[3].Value.ToString();
            txtChargesRemarks.Text = dgvCharge.Rows[rowIndex].Cells[4].Value.ToString();
            cmbpolcode.Text = dgvCharge.Rows[rowIndex].Cells[5].Value.ToString();

        }

        private void dvgCharge_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = e.RowIndex;
            textBox1.Text = dgvCharge.Rows[rowIndex].Cells[0].Value.ToString();
            cmbCaseCode.Text = dgvCharge.Rows[rowIndex].Cells[1].Value.ToString();
            txtChargesCaseHeading.Text = dgvCharge.Rows[rowIndex].Cells[2].Value.ToString();
            txtChargesChargeSheet.Text = dgvCharge.Rows[rowIndex].Cells[3].Value.ToString();
            txtChargesRemarks.Text = dgvCharge.Rows[rowIndex].Cells[4].Value.ToString();
            cmbpolcode.Text = dgvCharge.Rows[rowIndex].Cells[5].Value.ToString();

        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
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

        private void btnCharge_Click(object sender, EventArgs e)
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login  login = new Login(); 
            login.Show();
            this.Hide();
        }

        private void btnChargesCancel_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Select the ID!");

                return;
            }
            else
            {
                int id;
                if (!int.TryParse(textBox1.Text, out id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }
                
              
                MessageBox.Show("Successfully Deleted!");
                Connnection.DeleteChargeRecordData(id);
                ClearFields();
                dgvCharge.DataSource = Connnection.ShowChargeData();

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
