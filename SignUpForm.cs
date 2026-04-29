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
            Role_txt.SelectedIndex = -1;
            Password_txt.PasswordChar = '*';

            CardNo_text.Visible = false;
            CardNo_label.Visible = false;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private bool ValidateInputs()
        {
            // Full Name
            if (string.IsNullOrWhiteSpace(Name_txt.Text))
            {
                MessageBox.Show("Full name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Name_txt.Focus();
                return false;
            }


            // Email
            if (string.IsNullOrWhiteSpace(Email_txt.Text))
            {
                MessageBox.Show("Email is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Email_txt.Focus();
                return false;
            }
            if (!Email_txt.Text.Contains("@") || !Email_txt.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Email_txt.Focus();
                return false;
            }

            // Password
            if (string.IsNullOrWhiteSpace(Password_txt.Text))
            {
                MessageBox.Show("Password is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Password_txt.Focus();
                return false;
            }

            if (Password_txt.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Password_txt.Focus();
                return false;
            }
            // Role
            if (Role_txt.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Role_txt.Focus();
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return; 

            string fullName = Name_txt.Text.Trim();
            string email = Email_txt.Text.Trim();
            string pass = Password_txt.Text;
            string role = Role_txt.SelectedItem.ToString().ToUpper();
            string cardNo = CardNo_text.Text;

            try
            {
                OracleConnection conn = new OracleConnection("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)));User Id=UberApp;Password=UberApp123;");
                conn.Open();

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = "INSERT INTO USERS (FULL_NAME, EMAIL, PHONE, PASS, USER_ROLE) VALUES (:fullName, :email, :phone, :pass, :role)";
                cmd.Parameters.Add("FULL_NAME", OracleDbType.Varchar2).Value = fullName;
                cmd.Parameters.Add("EMAIL", OracleDbType.Varchar2).Value = email;
                cmd.Parameters.Add("PHONE", OracleDbType.Varchar2).Value = Phone_Txt.Text;
                cmd.Parameters.Add("PASS", OracleDbType.Varchar2).Value = pass;
                cmd.Parameters.Add("USER_ROLE", OracleDbType.Varchar2).Value = role;
                cmd.ExecuteNonQuery();

                OracleCommand idCmd = new OracleCommand("SELECT USER_SEQ.CURRVAL FROM DUAL", conn);
                int newUserId = Convert.ToInt32(idCmd.ExecuteScalar());

                if (role == "PASSENGER")
                {
                    OracleCommand cardCmd = new OracleCommand();
                    cardCmd.Connection = conn;
                    cardCmd.CommandText = "INSERT INTO CARDS (USER_ID, CARD_NUMBER, BALANCE) VALUES (:userId, :cardNumber, 500)";
                    cardCmd.Parameters.Add("userId", OracleDbType.Decimal).Value = newUserId;
                    cardCmd.Parameters.Add("cardNumber", OracleDbType.Varchar2).Value = cardNo;
                    cardCmd.ExecuteNonQuery();
                }

                // If DRIVER, insert into DRIVERS table
                if (role == "DRIVER")
                {
                    OracleCommand driverCmd = new OracleCommand();
                    driverCmd.Connection = conn;
                    driverCmd.CommandText = "INSERT INTO DRIVERS (USER_ID, RATING, EARNINGS, IS_AVAILABLE) VALUES (:userId, 0, 0, 'Y')";
                    driverCmd.Parameters.Add("userId", OracleDbType.Decimal).Value = newUserId;
                    driverCmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Account created successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                new LoginForm().Show();
            }
            catch (OracleException ex)
            {
               
                if (ex.Number == 1)
                    MessageBox.Show("This email is already registered. Please use a different email.",
                        "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show($"Database error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void Role_txt_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = Role_txt.SelectedItem.ToString().ToUpper();
            CardNo_text.Visible = (role == "PASSENGER");
            CardNo_label.Visible = (role == "PASSENGER");

        }
    }
}
