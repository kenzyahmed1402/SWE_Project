using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWE_Project
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        private void OpenForm(Form childForm)
        {
            MainPanel.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            MainPanel.Controls.Add(childForm);
            childForm.Show();
        }

        private void tripsButton_Click(object sender, EventArgs e)
        {
            OpenForm(new ReportForm());
        }

        private void driversButton_Click(object sender, EventArgs e)
        {
            OpenForm(new DriverReportForm());
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            OpenForm(new LoginForm());
        }

        private void signupButton_Click(object sender, EventArgs e)
        {
            OpenForm(new SignUpForm());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
