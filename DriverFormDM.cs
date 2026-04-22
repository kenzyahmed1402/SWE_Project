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
    public partial class DriverFormDM : Form
    {

         int driver_Id;
         String _connStr ="Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))" +"(CONNECT_DATA=(SID=ORCL)));User Id=pola;Password=0000;";

        //Making Adapter + Dataset for commandbuilder can update
        OracleDataAdapter driverAdapter;
        DataSet driverDataSet;

        OracleDataAdapter tripsAdapter;
        DataSet tripsDataSet;

        OracleDataAdapter ratingsAdapter;
        DataSet ratingsDataSet;


        public DriverFormDM(int driverId)
        {
            InitializeComponent();
            driver_Id = driverId;
            grpProfile.Visible = false;

        }

        private void DriverFormDM_Load(object sender, EventArgs e)
        {
            cmbStatusFilter.Items.AddRange(new string[]
            {
                "COMPLETED", "ACCEPTED", "CANCELLED"
            });
            cmbStatusFilter.SelectedIndex = 0;
            LoadPendingTrips();
        }



        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void status_Click(object sender, EventArgs e)
        {

        }

        private void btnLoadTrips_Click(object sender, EventArgs e)
        {
            string statusFilter = cmbStatusFilter.SelectedItem.ToString();

            OracleConnection conn = new OracleConnection(_connStr);

            OracleCommand cmd = new OracleCommand(
                @"SELECT TRIP_ID, PICKUP_LOC, DESTINATION, TOTAL_FARE, STATUS 
          FROM TRIPS 
          WHERE DRIVER_ID = :driverId 
          AND UPPER(STATUS) = UPPER(:status)", conn);

            cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
            cmd.Parameters.Add("status", OracleDbType.Varchar2).Value = statusFilter;

            tripsAdapter = new OracleDataAdapter(cmd);
            tripsDataSet = new DataSet();

            tripsAdapter.Fill(tripsDataSet, "Trips");

            dgvFilteredTrips.DataSource = tripsDataSet.Tables["Trips"];
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void grpDriverRatings_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoadRatings_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(_connStr);
            OracleCommand cmd = new OracleCommand(@"SELECT TRIP_ID, RATING_VALUE, COMPLAINT
                                                    FROM RATINGS
                                                    WHERE DRIVER_ID = :driverId", conn);
            cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
            ratingsAdapter = new OracleDataAdapter(cmd);
            ratingsDataSet = new DataSet();

            ratingsAdapter.Fill(ratingsDataSet, "Ratings");

            dgvRatings.DataSource = ratingsDataSet.Tables["Ratings"];
            dgvRatings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            int tripId = Convert.ToInt32(
                dgvPending.SelectedRows[0].Cells["TRIP_ID"].Value);

            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                var assignCmd = new OracleCommand(
                    "UPDATE TRIPS SET DRIVER_ID = :driverId WHERE TRIP_ID = :tripId",
                    conn);

                assignCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                assignCmd.Parameters.Add("tripId", OracleDbType.Int32).Value = tripId;

                assignCmd.ExecuteNonQuery();
                // 2️⃣ Call stored procedure to update status
                var statusCmd = new OracleCommand("UpdateTripStatus", conn);
                statusCmd.CommandType = CommandType.StoredProcedure;

                statusCmd.Parameters.Add("p_trip_id", OracleDbType.Int32).Value = tripId;
                statusCmd.Parameters.Add("p_status", OracleDbType.Varchar2).Value = "ACCEPTED";

                statusCmd.ExecuteNonQuery();

                MessageBox.Show("Trip accepted successfully!");

                LoadPendingTrips();
            }
        }

        private void grpIncTrips_Enter(object sender, EventArgs e)
        {

        }

        private void BtnDecline_Click(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            int tripId = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["TRIP_ID"].Value);

            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                // 1 — Reset DRIVER_ID to NULL, keep STATUS as PENDING for other drivers
                var assignCmd = new OracleCommand(
                    "UPDATE TRIPS SET DRIVER_ID = NULL, STATUS = 'PENDING' " +
                    "WHERE TRIP_ID = :tripId", conn);
                assignCmd.Parameters.Add("tripId", OracleDbType.Int32).Value = tripId;
                assignCmd.ExecuteNonQuery();

                // 2 — Record that THIS driver declined this trip
                var declineCmd = new OracleCommand(
                    "INSERT INTO DECLINED_TRIPS (DRIVER_ID, TRIP_ID) VALUES (:driverId, :tripId)", conn);
                declineCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                declineCmd.Parameters.Add("tripId", OracleDbType.Int32).Value = tripId;
                declineCmd.ExecuteNonQuery();

                MessageBox.Show("Trip declined. It will be available for other drivers.");
                LoadPendingTrips();
            }
        }
        

        private void grpDriver_Enter_1(object sender, EventArgs e)
        {

        }
        private void btnViewProfile_Click(object sender, EventArgs e)
        {
            grpProfile.Visible = !grpProfile.Visible;

            if (grpProfile.Visible) {
                btnViewProfile.Text = "Hide Profile";
                LoadDriverData();
            }
                
            else
                btnViewProfile.Text = "View Profile";
        }

        // grpProfile Box
        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void LoadDriverData()
        {
            OracleConnection conn = new OracleConnection(_connStr);

            OracleCommand cmd = new OracleCommand(
                "SELECT DRIVER_ID, EARNINGS, IS_AVAILABLE, RATING " +
                "FROM DRIVERS WHERE DRIVER_ID = :driverId", conn);

            cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;

            driverAdapter = new OracleDataAdapter(cmd);
            driverDataSet = new DataSet();

            OracleCommandBuilder builder = new OracleCommandBuilder(driverAdapter);

            driverAdapter.Fill(driverDataSet, "Driver");

            dgvDriver.DataSource = driverDataSet.Tables["Driver"];
        }
        private void dgvDriver_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void LoadPendingTrips()
        {
            OracleConnection conn = new OracleConnection(_connStr);

            OracleCommand cmd = new OracleCommand("Pola.GET_PENDING_TRIPS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            // Pass current driver so their declined trips are hidden from them
            cmd.Parameters.Add("P_DRIVER_ID", OracleDbType.Int32).Value = driver_Id;
            cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            tripsAdapter = new OracleDataAdapter(cmd);
            tripsDataSet = new DataSet();

            tripsAdapter.Fill(tripsDataSet, "Trips");

            dgvPending.DataSource = tripsDataSet.Tables["Trips"];
        }

        private void dgvPending_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var conn = new OracleConnection(_connStr);

            var cmd = new OracleCommand(
                "SELECT TRIP_ID, PICKUP_LOC, DESTINATION, Base Fare, STATUS " +
                "FROM TRIPS WHERE STATUS = 'PENDING' AND DRIVER_ID IS NULL", conn);

            tripsAdapter = new OracleDataAdapter(cmd);
            tripsDataSet = new DataSet();

            tripsAdapter.Fill(tripsDataSet, "Trips");

            dgvPending.DataSource = tripsDataSet.Tables["Trips"];

        }

      
    }
}
