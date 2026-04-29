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
         String _connStr ="Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))" + "(CONNECT_DATA=(SID=ORCL)));User Id=UberApp;Password=UberApp123;";

        //Making Adapter + Dataset for commandbuilder can update
        OracleDataAdapter driverAdapter;
        DataSet driverDataSet;

        OracleDataAdapter tripsAdapter;
        DataSet tripsDataSet;

        OracleDataAdapter ratingsAdapter;
        DataSet ratingsDataSet;

        int accepted_TripId = 0;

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
                "COMPLETED", "CANCELLED"
            });
            cmbStatusFilter.SelectedIndex = -1;

            cmbStatusUpdate.Items.AddRange(new string[]
            {
                "COMPLETED", "CANCELLED","DRIVER_ON_WAY","DRIVER_ARRIVED","IN_PROGRESS"
            });
            cmbStatusUpdate.SelectedIndex = -1;


            CheckAndLockIfOnTrip();
            LoadAvailability();
            LoadPendingTrips();
        }


        private void CheckAndLockIfOnTrip()
        {
            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                var cmd = new OracleCommand(
                    "SELECT TRIP_ID FROM TRIPS " +
                    "WHERE DRIVER_ID = :driverId " +
                    "AND STATUS IN ('ACCEPTED','DRIVER_ON_WAY','DRIVER_ARRIVED','IN_PROGRESS') " +
                    "AND ROWNUM = 1", conn);
                cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    // Restore accepted trip ID and fill textbox
                    accepted_TripId = Convert.ToInt32(result);
                    TripId_txt.Text = accepted_TripId.ToString();
                    TripId_txt.Enabled = false;

                    // Lock radio buttons
                    radioBtn_no.Checked = true;
                    radioBtn_yes.Enabled = false;
                    radioBtn_no.Enabled = false;
                    btn_Save.Enabled = false;
                }
                else
                {
                    accepted_TripId = 0;
                    TripId_txt.Text = "";
                    TripId_txt.Enabled = false;

                    radioBtn_yes.Enabled = true;
                    radioBtn_no.Enabled = true;
                    btn_Save.Enabled = true;
                }
            }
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

            int tripId = Convert.ToInt32(dgvPending.SelectedRows[0].Cells["TRIP_ID"].Value);

            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                OracleCommand cmd = new OracleCommand("ACCEPT_TRIP", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                cmd.Parameters.Add("P_TRIP_ID", OracleDbType.Int32).Value = tripId;
                cmd.Parameters.Add("P_DRIVER_ID", OracleDbType.Int32).Value = driver_Id;

                cmd.ExecuteNonQuery();

                accepted_TripId = tripId;
                TripId_txt.Text = tripId.ToString();
                TripId_txt.Enabled = false;

                MessageBox.Show("Trip accepted successfully!");

                // Switch radio to No and lock both — can't change until trip is done
                radioBtn_no.Checked = true;
                radioBtn_yes.Enabled = false;
                radioBtn_no.Enabled = false;
                btn_Save.Enabled = false;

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

                var cmd = new OracleCommand("DECLINE_TRIP", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;

                cmd.Parameters.Add("P_TRIP_ID", OracleDbType.Int32).Value = tripId;
                cmd.Parameters.Add("P_DRIVER_ID", OracleDbType.Int32).Value = driver_Id;

                cmd.ExecuteNonQuery();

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
            using (var checkConn = new OracleConnection(_connStr))
            {
                checkConn.Open();

                // Check if driver is available
                var availCmd = new OracleCommand(
                    "SELECT IS_AVAILABLE FROM DRIVERS WHERE DRIVER_ID = :driverId", checkConn);
                availCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                string isAvailable = availCmd.ExecuteScalar().ToString().Trim();

                if (isAvailable == "N")
                {
                    // Check WHY they are unavailable — active trip or manually offline
                    var tripCmd = new OracleCommand(
                        "SELECT COUNT(*) FROM TRIPS " +
                        "WHERE DRIVER_ID = :driverId " +
                        "AND STATUS IN ('ACCEPTED', 'DRIVER_ON_WAY', 'DRIVER_ARRIVED', 'IN_PROGRESS')", checkConn);
                    tripCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;

                    int activeTrips = Convert.ToInt32(tripCmd.ExecuteScalar());

                    dgvPending.DataSource = null;

                    if (activeTrips > 0)
                        // Driver is on an active trip
                        MessageBox.Show("You are currently on a trip. No new trips available.");
                    else
                        // Driver manually went offline
                        MessageBox.Show("You are offline. Switch to available to receive new trips.");

                    return;
                }
            }

            // Driver is available — load pending trips via stored procedure
            OracleConnection conn = new OracleConnection(_connStr);

            OracleCommand cmd = new OracleCommand("GET_PENDING_TRIPS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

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

        private void Trip_label_Click(object sender, EventArgs e)
        {

        }

        private void TripId_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_UpdateStatus_Click(object sender, EventArgs e)
        {

            if (accepted_TripId == 0)
            {
                MessageBox.Show("No accepted trip found. Please accept a trip first.");
                return;
            }
            if (cmbStatusUpdate.SelectedItem == null)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            string newStatus = cmbStatusUpdate.SelectedItem.ToString();

            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();
                var cmd = new OracleCommand("UPDATETRIPSTATUS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.BindByName = true;
                cmd.Parameters.Add("p_trip_id", OracleDbType.Int32).Value = accepted_TripId;
                cmd.Parameters.Add("p_new_status", OracleDbType.Varchar2).Value = newStatus;
                cmd.Parameters.Add("p_driver_id", OracleDbType.Int32).Value = driver_Id;

                cmd.CommandTimeout = 5;

                cmd.ExecuteNonQuery();

                MessageBox.Show($"Trip {accepted_TripId} marked as {newStatus} successfully!");

                // Only reset everything when the trip is fully done
                if (newStatus == "COMPLETED" || newStatus == "CANCELLED")
                {
                    accepted_TripId = 0;
                    TripId_txt.Text = "";
                    TripId_txt.Enabled = false;

                    radioBtn_yes.Checked = true;
                    radioBtn_yes.Enabled = true;
                    radioBtn_no.Enabled = true;
                    btn_Save.Enabled = true;

                    LoadAvailability();
                    LoadPendingTrips();
                }

                // Always reset the combo box after any update
                cmbStatusUpdate.SelectedIndex = -1;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grpAvailability_Enter(object sender, EventArgs e)
        {

        }

        
        private void btn_Save_Click(object sender, EventArgs e)
        {
            string currentAvail;

            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                var checkCmd = new OracleCommand(
                    "SELECT IS_AVAILABLE FROM DRIVERS WHERE DRIVER_ID = :driverId", conn);
                checkCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                currentAvail = checkCmd.ExecuteScalar().ToString().Trim();
            }

            // No change made
            if (currentAvail == "Y" && radioBtn_yes.Checked)
            {
                MessageBox.Show("You are already available.");
                return;
            }

            if (currentAvail == "N" && radioBtn_no.Checked)
            {
                MessageBox.Show("You are already offline.");
                return;
            }

            // Y → N : always allowed
            if (currentAvail == "Y" && radioBtn_no.Checked)
            {
                using (var conn = new OracleConnection(_connStr))
                {
                    conn.Open();

                    var cmd = new OracleCommand(
                        "UPDATE DRIVERS SET IS_AVAILABLE = 'N' WHERE DRIVER_ID = :driverId", conn);
                    cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("You are now offline. You will not receive new trips.");
                    LoadAvailability();
                    LoadPendingTrips();
                }
            }

            // N → Y : only allowed if no active trip
            else if (currentAvail == "N" && radioBtn_yes.Checked)
            {
                using (var conn = new OracleConnection(_connStr))
                {
                    conn.Open();

                    // Check active trips only
                    var checkCmd = new OracleCommand(
                        "SELECT COUNT(*) FROM TRIPS " +
                        "WHERE DRIVER_ID = :driverId " +
                        "AND STATUS IN ('ACCEPTED','DRIVER_ON_WAY','DRIVER_ARRIVED','IN_PROGRESS')", conn);
                    checkCmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;

                    int activeTrips = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (activeTrips > 0)
                    {
                        // Blocked — mid trip
                        MessageBox.Show("You cannot go online. You are still assigned to an active trip.");
                        radioBtn_no.Checked = true;
                        return;
                    }

                    // Safe to go online
                    var cmd = new OracleCommand(
                        "UPDATE DRIVERS SET IS_AVAILABLE = 'Y' WHERE DRIVER_ID = :driverId", conn);
                    cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("You are now online and will receive new trips.");
                    LoadAvailability();
                    LoadPendingTrips();
                }
            }
        }

        private void radioBtn_yes_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioBtn_no_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void LoadAvailability()
        {
            using (var conn = new OracleConnection(_connStr))
            {
                conn.Open();

                var cmd = new OracleCommand(
                    "SELECT IS_AVAILABLE FROM DRIVERS WHERE DRIVER_ID = :driverId", conn);
                cmd.Parameters.Add("driverId", OracleDbType.Int32).Value = driver_Id;

                string isAvailable = cmd.ExecuteScalar().ToString().Trim();

                if (isAvailable == "Y")
                {
                    radioBtn_yes.Checked = true;
                    radioBtn_no.Checked = false;
                }
                else
                {
                    radioBtn_no.Checked = true;
                    radioBtn_yes.Checked = false;
                }
            }
        }

        private void cmbStatusUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var conn = new OracleConnection(_connStr))
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            new LoginForm().Show();
            this.Close();
        }
    }
}
