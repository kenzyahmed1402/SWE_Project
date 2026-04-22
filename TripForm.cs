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
    public partial class TripForm : Form
    {
        private int passengerId;
        OracleConnection conn = new OracleConnection("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SID=ORCL)));User Id=UberApp;Password=UberApp123;");

        public TripForm(int passengerId)
        {
            InitializeComponent();
            this.passengerId = passengerId;
        }

        // ── Form Load ────────────────────────────────────────────────────────
        private void TripForm_Load(object sender, EventArgs e)
        {
            LoadLocations();
            LoadTripHistory();
        }

        // ── Load locations into ComboBoxes ───────────────────────────────────
        private void LoadLocations()
        {
            string[] locations = {
                "Nasr City", "Maadi", "Heliopolis",
                "Downtown Cairo", "Giza", "New Cairo",
                "6th of October", "Zamalek"
            };

            PickUpCombo.Items.Clear();
            DestinationCombo.Items.Clear();

            foreach (string loc in locations)
            {
                PickUpCombo.Items.Add(loc);
                DestinationCombo.Items.Add(loc);
            }

            PickUpCombo.SelectedIndex = 0;
            DestinationCombo.SelectedIndex = 1;
        }

        // ── Update fare when locations change ────────────────────────────────
        private void PickUpCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFare();
        }

        private void DestinationCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFare();
        }

        private void UpdateFare()
        {
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;

            cmd.CommandText = @"SELECT BASE_FARE 
                            FROM FARE_TABLE 
                            WHERE FROM_LOCATION = (SELECT LOCATION_ID FROM LOCATIONS WHERE LOCATION_NAME = :pickup)
                            AND TO_LOCATION = (SELECT LOCATION_ID FROM LOCATIONS WHERE LOCATION_NAME = :destination)";
            cmd.Parameters.Add("pickup", OracleDbType.Varchar2).Value = PickUpCombo.SelectedItem.ToString();
            cmd.Parameters.Add("destination", OracleDbType.Varchar2).Value = DestinationCombo.SelectedItem.ToString();

            OracleDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                BaseFare.Text = "Estimated Fare: " + reader["BASE_FARE"].ToString() + " EGP";
            }
            else
            {
                BaseFare.Text = "No fare found.";
            }

            reader.Close();
        }

        // ── A2: INSERT without procedure — Book a trip ───────────────────────
        private void BookBtn_Click(object sender, EventArgs e)
        {
            if (PickUpCombo.SelectedItem == null || DestinationCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select pickup and destination.");
                return;
            }

            if (PickUpCombo.SelectedItem.ToString() == DestinationCombo.SelectedItem.ToString())
            {
                MessageBox.Show("Pickup and destination cannot be the same!");
                return;
            }

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO TRIPS 
                (PASSENGER_ID, PICKUP_LOC, DESTINATION, STATUS, BASE_FARE, REQUEST_TIME)
                VALUES 
                (:passengerId, :pickup, :destination, 'PENDING', 45, SYSDATE)";

            cmd.Parameters.Add("passengerId", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("pickup", OracleDbType.Varchar2).Value = PickUpCombo.SelectedItem.ToString();
            cmd.Parameters.Add("destination", OracleDbType.Varchar2).Value = DestinationCombo.SelectedItem.ToString();

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Trip booked successfully! Status: PENDING");
            LoadTripHistory();
        }


        // ── Cancel Trip ──────────────────────────────────────────────────────
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (TripsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a trip to cancel.");
                return;
            }

            string status = TripsGrid.SelectedRows[0].Cells["STATUS"].Value.ToString();
            if (status == "COMPLETED" || status == "CANCELLED")
            {
                MessageBox.Show("This trip cannot be cancelled.");
                return;
            }

            int tripId = Convert.ToInt32(TripsGrid.SelectedRows[0].Cells["TRIP_ID"].Value);

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "CANCEL_TRIP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            cmd.Parameters.Add("P_TRIP_ID", OracleDbType.Decimal).Value = tripId;
            cmd.Parameters.Add("P_CANCEL_FEE", OracleDbType.Decimal).Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            decimal fee = ((OracleDecimal)cmd.Parameters["P_CANCEL_FEE"].Value).ToInt32();
            MessageBox.Show("Trip cancelled. Cancellation fee: " + fee + " EGP");
            LoadTripHistory();
        }
        // ── A4: Multiple rows via SYS_REFCURSOR ──────────────────────────────
        private void LoadTripHistory()
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GetTripsByPassenger";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            cmd.Parameters.Add("P_PASSENGER_ID", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);
            DataTable dt = new DataTable();

            conn.Open();
            adapter.Fill(dt);
            conn.Close();

            TripsGrid.DataSource = dt;
        }

        private void LoadHisBtn_Click(object sender, EventArgs e)
        {
            LoadTripHistory();
        }

        // ── Filter trip history ──────────────────────────────────────────────
        private void FilterBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FilterTxt.Text))
            {
                LoadTripHistory();
                return;
            }

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT T.TRIP_ID, T.PICKUP_LOC, T.DESTINATION,
                                       T.STATUS, T.BASE_FARE, T.WAITING_FEE,
                                       T.TOTAL_FARE, T.PAYMENT_STATUS,
                                       TO_CHAR(T.REQUEST_TIME,'YYYY-MM-DD HH24:MI') AS REQUEST_TIME
                                FROM   TRIPS T
                                WHERE  T.PASSENGER_ID = :passengerId
                                AND    UPPER(T.DESTINATION) LIKE UPPER(:filter)
                                ORDER BY T.REQUEST_TIME DESC";

            cmd.Parameters.Add("passengerId", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("filter", OracleDbType.Varchar2).Value = "%" + FilterTxt.Text + "%";

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);
            DataTable dt = new DataTable();

            conn.Open();
            adapter.Fill(dt);
            conn.Close();

            TripsGrid.DataSource = dt;
        }

       
    }
}