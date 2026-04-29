using System;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace SWE_Project
{
    public partial class ReportForm : Form
    {
        Trip cr;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            cr = new Trip();

            // Add status options manually
            comboBox1.Items.Add("COMPLETED");
            comboBox1.Items.Add("CANCELLED");
            comboBox1.Items.Add("PENDING");
            comboBox1.Items.Add("IN_PROGRESS");
            comboBox1.Items.Add("ACCEPTED");
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                cr = new Trip();

                // Set connection info
                ConnectionInfo connectionInfo = new ConnectionInfo();
                connectionInfo.ServerName = "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)))";
                connectionInfo.UserID = "UberApp";
                connectionInfo.Password = "UberApp123";
                connectionInfo.DatabaseName = "";

                // Apply to all tables
                foreach (Table table in cr.Database.Tables)
                {
                    TableLogOnInfo logonInfo = table.LogOnInfo;
                    logonInfo.ConnectionInfo = connectionInfo;
                    table.ApplyLogOnInfo(logonInfo);
                }

                // Apply parameter
                cr.SetParameterValue(0, comboBox1.SelectedItem.ToString());

                // Set report source
                crystalReportViewer1.ReportSource = cr;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}