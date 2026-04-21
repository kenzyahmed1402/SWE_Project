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
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)  // ← add this
        {
            Role_txt.Items.Add("Passenger");
            Role_txt.Items.Add("Driver");
            Role_txt.Items.Add("Admin");
            Role_txt.SelectedIndex = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullName = Name_txt.Text;
            string email = Email_txt.Text;
            string pass = Password_txt.Text;
            string role = Role_txt.SelectedItem.ToString().ToUpper(); 

            OracleConnection conn = new OracleConnection("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)));User Id=UberApp;Password=UberApp123;");
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "INSERT INTO USERS (FULL_NAME, EMAIL, PASS, USER_ROLE) VALUES (:fullName, :email, :pass, :role)";
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.Add("FULL_NAME", OracleDbType.Varchar2).Value = fullName;
            cmd.Parameters.Add("EMAIL", OracleDbType.Varchar2).Value = email;
            cmd.Parameters.Add("PASS", OracleDbType.Varchar2).Value = pass;
            cmd.Parameters.Add("USER_ROLE", OracleDbType.Varchar2).Value = role;

            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Account created successfully!");
            this.Hide();
            new LoginForm().Show(); // go back to login
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void Role_txt_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            
        }
    }
}
