using System;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace SWE_Project
{
    public partial class DriverReportForm : Form
    {
        DriverReport cr;

        public DriverReportForm()
        {
            InitializeComponent();

            cr = new DriverReport();
            comboBox1.Items.Add("COMPLETED");
            comboBox1.Items.Add("CANCELLED");
            comboBox1.Items.Add("PENDING");
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                cr = new DriverReport();

                ConnectionInfo connectionInfo = new ConnectionInfo();
                connectionInfo.ServerName = "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)))";
                connectionInfo.UserID = "UberApp";
                connectionInfo.Password = "UberApp123";
                connectionInfo.DatabaseName = "";

                foreach (Table table in cr.Database.Tables)
                {
                    TableLogOnInfo logonInfo = table.LogOnInfo;
                    logonInfo.ConnectionInfo = connectionInfo;
                    table.ApplyLogOnInfo(logonInfo);
                }

                cr.SetParameterValue("StatusFilter", comboBox1.SelectedItem.ToString());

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