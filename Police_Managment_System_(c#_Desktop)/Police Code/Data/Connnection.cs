using Policetutor.Buisness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Policetutor
{
    internal static class Connnection
    {
        public static SqlConnection MyConnection()
        {
            //address
            string connectionString = "Data Source=DESKTOP-FTB6IF4;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False";
            //establish connection
            SqlConnection Con = new SqlConnection(connectionString);
            //open Connection
            Con.Open();
            return Con;

        }

        //Login
        public static string AuthenticatePassword(string username)
        {
            SqlConnection myconnection = MyConnection();
            string query = "SELECT A_Password FROM Authentications WHERE A_Username = '" + username + "';";
            SqlCommand cmd = new SqlCommand(query, myconnection);
            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = cmd;
            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);
            string ans = myTable.Rows[0][0].ToString();
            return ans;
        }
 
        public static bool ValidateUser(string username, string password)
        {
            using (SqlConnection Con = MyConnection())
            {
                string query = "SELECT COUNT(*) FROM PolicesTbl WHERE EmpName = @username AND EmpPas = @password";
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                   
                    int result = (int)cmd.ExecuteScalar();
                    return result > 0;
                }
            }
        }




        //Polices
        public static void InsertPoliceRecordData(Police P1)
        {
            SqlConnection con = MyConnection();
            string query = "Insert into PolicesTbl(EmpName,EmpAddress,EmpPhone,EmpDes,EmpPas) VALUES ('" + P1.Name + "','" + P1.Address + "', '" + P1.Phone + "', '" + P1.Designation + "', '" + P1.Password + "')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
        public static void UpdatePoliceRecordData(Police P1)
        {
            SqlConnection con = MyConnection();
            string query = "Update PolicesTbl SET EmpName = '" + P1.Name + "',EmpAddress = '" + P1.Address + "',EmpPhone = '" + P1.Phone + "',EmpDes = '" + P1.Designation + "',EmpPas = '" + P1.Password + "' Where EmpCode='" + P1.Id + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }

        public static void DeletePoliceRecordData(int id)
        {
            SqlConnection con = MyConnection();
            string query = "Delete from PolicesTbl where EmpCode='" + id + "';";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }

        public static DataTable ShowPoliceRecordData()
        {
            SqlConnection myconnection = MyConnection();
            string query = "Select * FROM PolicesTbl";
            SqlCommand cmd = new SqlCommand(query, myconnection);
            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = cmd;
            myconnection.Close();
            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);
            return myTable;
        }



        //Criminal
        public static void InsertCriminalRecordData(Criminal C1)
        {
            SqlConnection connection = MyConnection();
            string query = "Insert into CriminalTbl(CrName,CrAddress,CrActivites) VALUES ('" + C1.CrName + "', '" + C1.CrAddress + "', '" + C1.CrActivites + "')";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateCriminalEditData(Criminal C1)
        {
            SqlConnection connection = MyConnection();
            string query = "Update CriminalTbl Set CrName='" + C1.CrName + "',CrAddress='" + C1.CrAddress + "',CrActivites='" + C1.CrActivites + "' Where CrCode='" + C1.CrCode + "';";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteCriminalDeleteData(int id)
        {
            SqlConnection con = MyConnection();
            string query = "Delete from CriminalTbl where CrCode='" + id + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }

        public static DataTable ShowCriminalData()
        {
            SqlConnection myconnection = MyConnection();
            string query = "Select* from CriminalTbl;";
            SqlCommand cmd = new SqlCommand(query, myconnection);
            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = cmd;
            myconnection.Close();
            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);
            return myTable;
        }

        //Cases

        public static DataTable ShowCaseData()
        {
            SqlConnection myconnection = MyConnection();
            string query = "Select  * From CaseTbl;";
            SqlCommand cmd= new SqlCommand(query, myconnection);
            SqlDataAdapter myAdapter= new SqlDataAdapter();
            myAdapter.SelectCommand = cmd;
            myconnection.Close();
            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);
            return myTable;
        }
        public static void InsertCaseRecordData(Case Ca1)
        {
            SqlConnection connection = MyConnection();
            String query = "Insert into CaseTbl(CType,CHeading,CDetail,CPlace,CDate,CPerson,CPersonName) VALUES('" + Ca1.Type + "', '" + Ca1.Heading + "', '" + Ca1.Detail + "', '" + Ca1.Place + "', '" + Ca1.Date + "','"+Ca1.CrCode+"','"+Ca1.CrName+"')";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.ExecuteNonQuery();
        }
        public static void UpdateCaseRecordData(Case Ca1)
        {
            SqlConnection myConnection= MyConnection();
            string query = "Update CaseTbl Set CType='" + Ca1.Type + "',CHeading='" + Ca1.Heading + "',CDetail='" + Ca1.Detail + "',CPlace='" + Ca1.Place + "',CDate='" + Ca1.Date + "',CPerson='" + Ca1.CrCode + "',CPersonName='" + Ca1.CrName + "' Where CNum='" + Ca1.Id + "';";
            SqlCommand cmd=new SqlCommand(query, myConnection);
            cmd.ExecuteNonQuery();
        }
        public static void DeleteCaseRecordData(int id)
        {
            SqlConnection myConnection= MyConnection();
            string query = "Delete From CaseTbl Where CNum='" + id + "'";
            SqlCommand cmd = new SqlCommand(query, myConnection);
            cmd.ExecuteNonQuery();
        }
                                                            
                                                            //  Aggregation
       public static void InsertChargeRecordForCase(int caseId, Charge Ch1)
         {
                SqlConnection myConnection= MyConnection();
                string query = "Insert into ChargesTbl(CaseCode,CaseHeading,ChargeSheet,Remarks,polCode) VALUES ('" + Ch1.CaID + "','" + Ch1.Heading + "','" + Ch1.Sheet + "','" + Ch1.Remarks + "','" + Ch1.PolCode + "');";
                SqlCommand cmd = new SqlCommand(query, myConnection);
                cmd.ExecuteNonQuery();
         }

                                                            //  Compostion
       public static void AddChargeToCase(int caseId, Charge charge)
        {
           SqlConnection con= MyConnection();
           string query = "INSERT INTO CaseCharge (CaseId, ChargeId) VALUES ('"+caseId+ "','"+charge+"')";
           SqlCommand command = new SqlCommand(query, con);
           command.ExecuteNonQuery();
        }
            

        public static void GetChargesForCase(int caseId)
        {
            
            List<Charge> charges = new List<Charge>();
            SqlConnection sql = MyConnection();
            string query = "SELECT * FROM Charge WHERE CaseId = '"+caseId+"'";
            SqlCommand command = new SqlCommand(query, sql);
  
            SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            Charge c1 = new Charge();
                            charges.Add(c1);                         
                        }
        }
            
        //Charges

        public static DataTable ShowChargeData()
        {

            
            SqlConnection myconnection = MyConnection();
            string query = "Select* from ChargesTbl;";
            SqlCommand cmd = new SqlCommand(query, myconnection);
            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = cmd;
            myconnection.Close();
            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);
            return myTable;

        }
        public static void InsertChargeRecordData(Charge Ch1)
        { 
            SqlConnection myConnection = MyConnection();
            string query = "Insert into ChargesTbl(CaseCode,CaseHeading,ChargeSheet,Remarks,polCode) VALUES ('"+Ch1.CaID+"','"+Ch1.Heading+"','"+Ch1.Sheet+"','"+Ch1.Remarks+"','"+Ch1.PolCode+"');";
            SqlCommand cmd = new SqlCommand(query,myConnection);
            cmd.ExecuteNonQuery();
        }
        public static void UpdateChargeRecordData(Charge Ch1)
        {
            SqlConnection con= MyConnection();
            string query = "Update ChargesTbl Set CaseCode='" + Ch1.CaID + "',CaseHeading='" + Ch1.Heading + "',ChargeSheet='" + Ch1.Sheet + "',Remarks='" + Ch1.Remarks + "',PolCode='" + Ch1.PolCode + "' Where ChNum='"+Ch1.ID+"'";
            SqlCommand cmd= new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
        public static void DeleteChargeRecordData(int id)
        {
            SqlConnection myConnection = MyConnection();
            string query = "Delete From ChargesTbl Where ChNum='" + id + "'";
            SqlCommand cmd = new SqlCommand(query, myConnection);
            cmd.ExecuteNonQuery();
        }


        public static string TotalCases()
        {
            SqlConnection con = MyConnection();
            string query = "Select Count(*) From CaseTbl;";
            SqlCommand cmd = new SqlCommand(query, con);
            int totalCases = (int)cmd.ExecuteScalar(); 
            return totalCases.ToString(); 
        }
        public static string TotalOfficers()
        {
            SqlConnection con = MyConnection();
            string query = "Select Count(*) From PolicesTbl;";
            SqlCommand cmd = new SqlCommand(query, con);
            int totalCases = (int)cmd.ExecuteScalar(); 
            return totalCases.ToString();
        }
        public static string TotalCriminals()
        {
            SqlConnection con = MyConnection();
            string query = "Select Count(*) From CriminalTbl;";
            SqlCommand cmd = new SqlCommand(query, con);
            int totalCases = (int)cmd.ExecuteScalar(); 
            return totalCases.ToString(); 
        }
    }
}
