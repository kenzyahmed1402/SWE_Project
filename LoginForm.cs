using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace SWE_Project
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {

            InitializeComponent();
            
        }

       
        private void Email_Txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Pass_Txt_TextChanged(object sender, EventArgs e)
        {

        }

        
    private void Login_Click(object sender, EventArgs e)
    {
        OracleConnection conn = new OracleConnection("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)));User Id=UberApp;Password=UberApp123;");
        conn.Open();

        OracleCommand cmd = new OracleCommand();
        cmd.Connection = conn;
        cmd.CommandText = "UBERAPP.LOGIN_USER";
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.BindByName = true;

        cmd.Parameters.Add("P_PHONE", OracleDbType.Varchar2, 100).Value = Phone_Txt.Text;
        cmd.Parameters.Add("P_PASS", OracleDbType.Varchar2, 100).Value = Pass_Txt.Text;

        cmd.Parameters.Add("P_USER_ID", OracleDbType.Int32).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("P_FULL_NAME", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("P_ROLE", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;
        cmd.ExecuteNonQuery();

    int userId = ((Oracle.ManagedDataAccess.Types.OracleDecimal)cmd.Parameters["P_USER_ID"].Value).ToInt32();

    if (userId == 0)
        {
            MessageBox.Show("Invalid phone number or password!");
        }
        else
        {
            string role = cmd.Parameters["P_ROLE"].Value.ToString();
            MessageBox.Show("Welcome " + cmd.Parameters["P_FULL_NAME"].Value.ToString());
                if (role == "PASSENGER")
                {
                    new TripForm(userId).Show();
                    this.Close();
                }
                if (role == "DRIVER")
                {
                    OracleCommand driverCmd = new OracleCommand(
                        "SELECT DRIVER_ID FROM DRIVERS WHERE USER_ID = :userId", conn);
                    driverCmd.Parameters.Add("userId", OracleDbType.Int32).Value = userId;
                    int driverId = Convert.ToInt32(driverCmd.ExecuteScalar());
                    new DriverFormDM(driverId).Show();
                    this.Close();
                }
            }

        conn.Close();
    }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Pass_Txt.PasswordChar = '*';
        }
    }
}
