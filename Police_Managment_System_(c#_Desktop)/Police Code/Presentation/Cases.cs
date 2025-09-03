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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Policetutor
{
    public partial class Cases : Form
    {
        public Cases()
        {
            InitializeComponent();
            GetCriminals();
            GetCriminalName();
        }

        private void pnlCase3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIndex = e.RowIndex;
            txtCaseCode.Text = dgvCases.Rows[rowIndex].Cells[0].Value.ToString();
            cmbCaseType.Text = dgvCases.Rows[rowIndex].Cells[1].Value.ToString();
            txtCaseHeading.Text = dgvCases.Rows[rowIndex].Cells[2].Value.ToString();
            txtCaseDetail.Text = dgvCases.Rows[rowIndex].Cells[3].Value.ToString();
            txtCasePlace.Text = dgvCases.Rows[rowIndex].Cells[4].Value.ToString();
            dtpCase.Text = dgvCases.Rows[rowIndex].Cells[5].Value.ToString();
            cmbPersonsInvolved.Text = dgvCases.Rows[rowIndex].Cells[6].Value.ToString();
            txtCName.Text = dgvCases.Rows[rowIndex].Cells[7].Value.ToString();
        }

        private void btnCaseRecord_Click(object sender, EventArgs e)
        {

            if (cmbCaseType.SelectedIndex == -1)
            {
                MessageBox.Show("Select a Type!");
                return;
            }

            // Specific validation for index 0
            else if (cmbCaseType.SelectedIndex == 0)
            {
                if (txtCName.Text == "" || txtCaseHeading.Text == "" || txtCasePlace.Text == "" || txtCaseDetail.Text == "")
                {
                    MessageBox.Show("Fill all the Fields!");
                    return;
                }
            }

            // General validation for all indexes
            else if (txtCName.Text == "" || txtCaseHeading.Text == "" || txtCasePlace.Text == "" || txtCaseDetail.Text == "" || dtpCase.Value == DateTime.MinValue)
            {
                MessageBox.Show("Fill all the fields!");

                return;
            }
            else
            {
                string type = cmbCaseType.Text;
                string heading = txtCaseHeading.Text;
                string detail = txtCaseDetail.Text;
                string place = txtCasePlace.Text;
                string date = dtpCase.Value.ToString("dddd, MMMM dd, yyyy");
                int crcode;
                if (!int.TryParse(cmbPersonsInvolved.Text, out crcode))
                {
                    MessageBox.Show("Invalid Persons Involved Code!");
                    return;
                }
                string cname = txtCName.Text;

                Case Ca1 = new Case(type, heading, detail, place, date, crcode, cname);
                Connnection.InsertCaseRecordData(Ca1);
                MessageBox.Show("Successfully Recorded!");
                ClearFields();
                dgvCases.DataSource = Connnection.ShowCaseData();
            }
        }


        private void btnCaseEdit_Click(object sender, EventArgs e)
        {
            
            if (cmbCaseType.SelectedIndex == -1)
            {
                MessageBox.Show("Select the ID!");
                return;
            }

            // Specific validation for index 0
            else if (cmbCaseType.SelectedIndex == 0)
            {
                if (txtCaseCode.Text=="" || txtCName.Text == "" || txtCaseHeading.Text == "" || txtCasePlace.Text == "" || txtCaseDetail.Text == "")
                {
                    MessageBox.Show("Fill the Boxes!");
                    return;
                }
            }

            // General validation for all indexes
            else if (txtCName.Text == "" || txtCaseHeading.Text == "" || txtCasePlace.Text == "" || txtCaseDetail.Text == "" || dtpCase.Value == DateTime.MinValue)
            {
                MessageBox.Show("Fill all the fields!");

                return;
            }
            else
            {
                int id;
                if (!int.TryParse(txtCaseCode.Text, out id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }
                string type = cmbCaseType.Text;
                string heading = txtCaseHeading.Text;
                string detail = txtCaseDetail.Text;
                string place = txtCasePlace.Text;
                string date = dtpCase.Value.ToString("dddd, MMMM dd, yyyy");
                int crcode;
                string cname = txtCName.Text;
                if (!int.TryParse(cmbPersonsInvolved.Text, out crcode))

                {
                    MessageBox.Show("Invalid Persons Involved Code!");
                    return;
                }
                Case Ca1 = new Case(id,type, heading, detail, place, date, crcode, cname);
                Connnection.UpdateCaseRecordData(Ca1);
                MessageBox.Show("Successfully Edited!");
                ClearFields();
                dgvCases.DataSource = Connnection.ShowCaseData();
            }
        } 

        private void btnCaseCancel_Click(object sender, EventArgs e)
        {
           
            if (txtCaseCode.Text=="")
            {
                MessageBox.Show("Select the ID!");

                return;
            }
            else
            {
                int id;
                if (!int.TryParse(txtCaseCode.Text, out id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }
                int crcode;
                if (!int.TryParse(cmbPersonsInvolved.Text, out crcode))
                {
                    MessageBox.Show("Invalid Persons Involved Code!");
                    return;
                }
                string cname = txtCName.Text;

                Connnection.DeleteCaseRecordData(id);
                MessageBox.Show("Successfully Deleted!");
                ClearFields();  
                dgvCases.DataSource = Connnection.ShowCaseData();
            }
        }
    

        private void Cases_Load(object sender, EventArgs e)
        {
            dgvCases.DataSource = Connnection.ShowCaseData();
            txtuser.Text = Login.loggeduser;
        }

        private void cmbPersonsInvolved_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetCriminalName();
        }
        public void GetCriminals()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-FTB6IF4;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False");
            string query = "Select * From CriminalTbl";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CrCode", typeof(int));
            dt.Load(Rdr);
            cmbPersonsInvolved.ValueMember = "CrCode";
            cmbPersonsInvolved.DataSource = dt;
            con.Close();

        }
        public void GetCriminalName()
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-FTB6IF4;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False");
            string query = "Select * From CriminalTbl where CrCode="+cmbPersonsInvolved.SelectedValue.ToString()+"";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                txtCName.Text = dr["CrName"].ToString();
            }
            con.Close();
        }
        private void ClearFields()
        {
            cmbCaseType.SelectedIndex = -1;
            txtCaseHeading.Clear();
            txtCaseDetail.Clear();
            txtCasePlace.Clear();
            dtpCase.Value.ToString("dddd, MMMM dd, yyyy");
        }

        private void dgvCases_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int rowIndex = e.RowIndex;
            txtCaseCode.Text = dgvCases.Rows[rowIndex].Cells[0].Value.ToString();
            cmbCaseType.Text = dgvCases.Rows[rowIndex].Cells[1].Value.ToString();
            txtCaseHeading.Text = dgvCases.Rows[rowIndex].Cells[2].Value.ToString();
            txtCaseDetail.Text = dgvCases.Rows[rowIndex].Cells[3].Value.ToString();
            txtCasePlace.Text = dgvCases.Rows[rowIndex].Cells[4].Value.ToString();
            dtpCase.Text = dgvCases.Rows[rowIndex].Cells[5].Value.ToString();
            cmbPersonsInvolved.Text = dgvCases.Rows[rowIndex].Cells[6].Value.ToString();
            txtCName.Text = dgvCases.Rows[rowIndex].Cells[7].Value.ToString();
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

        private void btnCriminal_Click(object sender, EventArgs e)
        {
            Criminals criminals = new Criminals();
            criminals.Show();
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

        private void txtCaseCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCaseType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
