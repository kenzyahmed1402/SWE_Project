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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace SWE_Project
{
    public partial class TripForm : Form
    {
        private int pendingPayTripId = 0;
        private decimal pendingTotalFare = 0;
        private int currentDriverId = 0;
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
            grpRatings.Enabled = false;
            grbPayment.Visible = false;
            LoadLocations();
            LoadTripHistory();
            AutoFillLatestCompletedTrip();
            RefreshPaymentGroup();
        }

        //For Refreshing all text boxes in the payment Group box
        private void RefreshPaymentGroup()
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GET_PAYMENT_INFO";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            cmd.Parameters.Add("P_PASSENGER_ID", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("P_TRIP_ID", OracleDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("P_BASE_FARE", OracleDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("P_WAITING_FEE", OracleDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("P_TOTAL_FARE", OracleDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("P_BALANCE", OracleDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("P_CANCELLATION_FEE", OracleDbType.Decimal).Direction = ParameterDirection.Output;

            if (conn.State == ConnectionState.Closed) conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            var tripIdVal = cmd.Parameters["P_TRIP_ID"].Value;

            if (tripIdVal == null || (tripIdVal is OracleDecimal od && od.IsNull))
            {
                txt_trip_id.Text = "";
                txt_BaseFare.Text = "";
                txt_WaitingFare.Text = "";
                txt_totalFare.Text = "";
                CardBalance_txt.Text = "";
                btn_Pay.Enabled = false;
                grbPayment.Visible = false;
                return;
            }

            var baseFareVal = cmd.Parameters["P_BASE_FARE"].Value;
            var waitFeeVal = cmd.Parameters["P_WAITING_FEE"].Value;
            var totalFareVal = cmd.Parameters["P_TOTAL_FARE"].Value;
            var balanceVal = cmd.Parameters["P_BALANCE"].Value;
            var cancelFeeVal = cmd.Parameters["P_CANCELLATION_FEE"].Value;

            int baseFare = (baseFareVal == null || ((OracleDecimal)baseFareVal).IsNull) ? 0 : ((OracleDecimal)baseFareVal).ToInt32();
            int waitingFee = (waitFeeVal == null || ((OracleDecimal)waitFeeVal).IsNull) ? 0 : ((OracleDecimal)waitFeeVal).ToInt32();
            int totalFare = (totalFareVal == null || ((OracleDecimal)totalFareVal).IsNull) ? 0 : ((OracleDecimal)totalFareVal).ToInt32();
            int balance = (balanceVal == null || ((OracleDecimal)balanceVal).IsNull) ? 0 : ((OracleDecimal)balanceVal).ToInt32();
            int cancelFee = (cancelFeeVal == null || ((OracleDecimal)cancelFeeVal).IsNull) ? 0 : ((OracleDecimal)cancelFeeVal).ToInt32();


            pendingPayTripId = ((OracleDecimal)tripIdVal).ToInt32();
            pendingTotalFare = totalFare;

            txt_trip_id.Text = pendingPayTripId.ToString();



            // If cancellation fee exists, it's the only charge
            if (cancelFee > 0)
            {
                txt_BaseFare.Text = "0 EGP";
                txt_WaitingFare.Text = "0 EGP";
                txt_CancelFee.Text = cancelFee + " EGP";
                txt_totalFare.Text = cancelFee + " EGP";
                pendingTotalFare = cancelFee;
            }
            else
            {
                txt_BaseFare.Text = baseFare + " EGP";
                txt_WaitingFare.Text = waitingFee + " EGP";
                txt_CancelFee.Text = "0 EGP";
                txt_totalFare.Text = totalFare + " EGP";
            }



            CardBalance_txt.Text = balance + " EGP";

            if (balance >= totalFare)
            {
                btn_Pay.Enabled = true;
                CardBalance_txt.ForeColor = Color.Green;
            }
            else
            {
                btn_Pay.Enabled = false;
                CardBalance_txt.ForeColor = Color.Red;
            }

            grbPayment.Visible = true;
        }
        private void AutoFillLatestCompletedTrip()
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = cmd.CommandText = @"
                            SELECT TRIP_ID, DRIVER_ID FROM (
                                SELECT TRIP_ID, DRIVER_ID, END_TIME
                                FROM TRIPS 
                                WHERE PASSENGER_ID = :passengerId 
                                AND (
                                    STATUS = 'COMPLETED' 
                                    OR (STATUS = 'CANCELLED' AND DRIVER_ID IS NOT NULL)
                                )
                                AND TRIP_ID NOT IN (
                                    SELECT TRIP_ID FROM RATINGS 
                                    WHERE PASSENGER_ID = :passengerId2
                                )
                                ORDER BY END_TIME DESC
                            ) WHERE ROWNUM = 1";

            cmd.Parameters.Add("passengerId", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("passengerId2", OracleDbType.Decimal).Value = passengerId;

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                TripId_txt.Text = reader["TRIP_ID"].ToString();
                currentDriverId = reader["DRIVER_ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DRIVER_ID"]);
            }
            else
            {
                TripId_txt.Text = "No completed trips to rate";
                currentDriverId = 0;
            }

            reader.Close();
            conn.Close();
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

            PickUpCombo.SelectedIndex = -1;
            DestinationCombo.SelectedIndex = -1;
            UpdateFare();
        }

        private void UpdateFare()
        {
            if (PickUpCombo.SelectedItem == null || DestinationCombo.SelectedItem == null) return;

            if (PickUpCombo.SelectedItem.ToString() == DestinationCombo.SelectedItem.ToString())
            {
                BaseFare.Text = "Pickup and destination cannot be the same!";
                return;
            }

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"SELECT BASE_FARE FROM FARE_TABLE 
                                WHERE PICKUP_LOC = :pickup 
                                AND DESTINATION = :destination";
            cmd.Parameters.Add("pickup", OracleDbType.Varchar2).Value = PickUpCombo.SelectedItem.ToString();
            cmd.Parameters.Add("destination", OracleDbType.Varchar2).Value = DestinationCombo.SelectedItem.ToString();

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            object result = cmd.ExecuteScalar();
            conn.Close();


            if (result != null)
                BaseFare.Text = result.ToString() + " EGP";
            else
                BaseFare.Text = "0";
        }

        private DataTable previousData = null;
        // ── A4: Multiple rows via SYS_REFCURSOR ──────────────────────────────
        private void LoadTripHistory()
        {
            int? selectedTripId = null;
            if (TripsGrid.SelectedRows.Count > 0)
                selectedTripId = Convert.ToInt32(TripsGrid.SelectedRows[0].Cells["TRIP_ID"].Value);

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GETTRIPSBYPASSENGER";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;
            cmd.Parameters.Add("P_PASSENGER_ID", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("P_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);
            DataTable dt = new DataTable();

            if (conn.State == ConnectionState.Closed)
                conn.Open();
            adapter.Fill(dt);
            conn.Close();

            // Check for completed trips and show total fare
            if (previousData != null)
                CheckForStatusChanges(previousData, dt);

            previousData = dt;
            TripsGrid.DataSource = dt;

            // Restore selected row after refresh
            if (selectedTripId.HasValue)
            {
                foreach (DataGridViewRow row in TripsGrid.Rows)
                {
                    if (Convert.ToInt32(row.Cells["TRIP_ID"].Value) == selectedTripId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
        }

        private void CheckForStatusChanges(DataTable oldData, DataTable newData)
        {
            foreach (DataRow newRow in newData.Rows)
            {
                int tripId = Convert.ToInt32(newRow["TRIP_ID"]);
                string newStatus = newRow["STATUS"].ToString();

                DataRow[] oldRows = oldData.Select("TRIP_ID = " + tripId);
                if (oldRows.Length == 0) continue;

                string oldStatus = oldRows[0]["STATUS"].ToString();
                if (oldStatus == newStatus) continue;

                if (newStatus == "COMPLETED")
                {
                    decimal baseFare = Convert.ToDecimal(newRow["BASE_FARE"]);
                    decimal waitingFee = Convert.ToDecimal(newRow["WAITING_FEE"]);
                    decimal totalFare = Convert.ToDecimal(newRow["TOTAL_FARE"]);

                    MessageBox.Show(
                        $"Trip #{tripId} Completed!\n\n" +
                        $"Base Fare:    {baseFare} EGP\n" +
                        $"Waiting Fee:  {waitingFee} EGP\n" +
                        $"──────────────────\n" +
                        $"Total Fare:   {totalFare} EGP",
                        "Trip Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Auto-fill the rating box as soon as trip completes
                    RefreshPaymentGroup();
                    AutoFillLatestCompletedTrip();
                }
            }
        }


        private void DestinationCombo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            UpdateFare();
        }

        private void PickUpCombo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            UpdateFare();
        }

        private void CancelBtn_Click_1(object sender, EventArgs e)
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

            if (conn.State == ConnectionState.Closed)
                conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            decimal fee = ((OracleDecimal)cmd.Parameters["P_CANCEL_FEE"].Value).ToInt32();
            MessageBox.Show("Trip cancelled. Cancellation fee: " + fee + " EGP");

            

            // Set all other fees to zero, show only cancellation fee
            txt_BaseFare.Text = "0 EGP";
            txt_WaitingFare.Text = "0 EGP";          // if you have a waiting fee textbox
            txt_CancelFee.Text = fee + " EGP";
            txt_totalFare.Text = fee + " EGP";       // total = cancellation fee only

            if (fee > 0)
            {
                MessageBox.Show("Trip cancelled after driver acceptance.\nCancellation fee: " + fee + " EGP\n\nPlease pay the cancellation fee.",
                    "Trip Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Trip cancelled before driver acceptance.\nNo cancellation fee.",
                    "Trip Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_CancelFee.Text = "0 EGP";
            }



            LoadTripHistory();
            RefreshPaymentGroup();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BookBtn_Click_1(object sender, EventArgs e)
        {  // ── Step 1: Validate selections ──────────────────────────────────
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


            // ── Step 2: Get fare from FARE_TABLE ─────────────────────────────
            OracleCommand fareCmd = new OracleCommand();
            fareCmd.Connection = conn;
            fareCmd.CommandType = CommandType.Text;
            fareCmd.CommandText = "SELECT BASE_FARE FROM FARE_TABLE WHERE PICKUP_LOC = :pickup AND DESTINATION = :destination";
            fareCmd.Parameters.Add("pickup", OracleDbType.Varchar2).Value = PickUpCombo.SelectedItem.ToString();
            fareCmd.Parameters.Add("destination", OracleDbType.Varchar2).Value = DestinationCombo.SelectedItem.ToString();

            if (conn.State == ConnectionState.Closed) conn.Open();
            object fareResult = fareCmd.ExecuteScalar();
            conn.Close();

            if (fareResult == null)
            {
                MessageBox.Show("No fare found for this route. Please select a different route.",
                    "Fare Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int baseFare = Convert.ToInt32(fareResult);

            // ── Step 2: Check card balance BEFORE booking ────────────────────
            OracleCommand balanceCmd = new OracleCommand();
            balanceCmd.Connection = conn;
            balanceCmd.CommandText = "UBERAPP.GetCardBalance";
            balanceCmd.CommandType = CommandType.StoredProcedure;
            balanceCmd.BindByName = true;

            balanceCmd.Parameters.Add("p_user_id", OracleDbType.Decimal).Value = passengerId;
            balanceCmd.Parameters.Add("p_balance", OracleDbType.Decimal).Direction = ParameterDirection.Output;

            if (conn.State == ConnectionState.Closed) conn.Open();
            balanceCmd.ExecuteNonQuery();
            conn.Close();

            var balVal = balanceCmd.Parameters["p_balance"].Value;

            if (balVal == null || (balVal is OracleDecimal bd && bd.IsNull))
            {
                MessageBox.Show("No card linked to your account. Please add a card before booking.",
                    "No Card Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cardBalance = ((OracleDecimal)balVal).ToInt32();
           

            if (cardBalance < baseFare)
            {
                MessageBox.Show(
                    $"Insufficient card balance!\n\n" +
                    $"Card balance:  {cardBalance} EGP\n" +
                    $"Required:      {baseFare} EGP\n\n" +
                    $"Please top up your card before booking.",
                    "Insufficient Balance", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Step 3: Balance OK → insert trip ────────────────────────────
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO TRIPS 
                (PASSENGER_ID, PICKUP_LOC, DESTINATION, STATUS, BASE_FARE, WAITING_FEE, CANCELLATION_FEE)
                VALUES 
                (:passengerId, :pickup, :destination, 'PENDING', 45, 0, 0)";

            cmd.Parameters.Add("passengerId", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("pickup", OracleDbType.Varchar2).Value = PickUpCombo.SelectedItem.ToString();
            cmd.Parameters.Add("destination", OracleDbType.Varchar2).Value = DestinationCombo.SelectedItem.ToString();

            if (conn.State == ConnectionState.Closed) conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Trip booked successfully! Status: PENDING");
            LoadTripHistory();
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void BaseFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void TripsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LoadTripHistory();
        }

       
        private void formsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void TripHist_label_Click(object sender, EventArgs e)
        {

        }

        private void grpRatings_Enter(object sender, EventArgs e)
        {

        }

        private void Complaint_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void TripId_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtn_2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtn_3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtn_4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtn_5_CheckedChanged(object sender, EventArgs e)
        {
        }

        private int GetSelectedRating()
        {
            if (rbtn_1.Checked) return 1;
            if (rbtn_2.Checked) return 2;
            if (rbtn_3.Checked) return 3;
            if (rbtn_4.Checked) return 4;
            if (rbtn_5.Checked) return 5;
            return 0;
        }

        private void Save_btn_Click(object sender, EventArgs e)
        {
            int rating = GetSelectedRating();

            if (string.IsNullOrEmpty(TripId_txt.Text) || !int.TryParse(TripId_txt.Text, out int tripId))
            {
                MessageBox.Show("No valid Trip ID.");
                return;
            }

            if (rating == 0)
            {
                MessageBox.Show("Please select a rating.");
                return;
            }

            if (currentDriverId == 0)
            {
                MessageBox.Show("No driver assigned to this trip.");
                return;
            }

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = @"INSERT INTO RATINGS (TRIP_ID, PASSENGER_ID, DRIVER_ID, RATING_VALUE, COMPLAINT)
                        VALUES (:tripId, :passengerId, :driverId, :rating, :complaint)";

            cmd.Parameters.Add("TRIP_ID", OracleDbType.Decimal).Value = tripId;
            cmd.Parameters.Add("PASSENGER_ID", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("DRIVER_ID", OracleDbType.Decimal).Value = currentDriverId;
            cmd.Parameters.Add("RATING_VALUE", OracleDbType.Decimal).Value = rating;
            cmd.Parameters.Add("COMPLAINT", OracleDbType.Varchar2).Value = Complaint_txt.Text.Trim();

            if (conn.State == ConnectionState.Closed)
                conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Rating saved successfully!");
            AutoFillLatestCompletedTrip();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_trip_id_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_BaseFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_WaitingFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_totalFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void CardBalance_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Pay_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "PAY_TRIP";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.BindByName = true;

            cmd.Parameters.Add("P_TRIP_ID", OracleDbType.Decimal).Value = pendingPayTripId;
            cmd.Parameters.Add("P_PASSENGER_ID", OracleDbType.Decimal).Value = passengerId;
            cmd.Parameters.Add("P_RESULT", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;

            if (conn.State == ConnectionState.Closed) conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            string result = cmd.Parameters["P_RESULT"].Value.ToString();

            switch (result)
            {
                case "SUCCESS":
                    MessageBox.Show(
                        $"Payment of {pendingTotalFare} EGP successful!\nYou can now rate your trip.",
                        "Payment Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    grbPayment.Visible = false;
                    grpRatings.Enabled = true;
                    AutoFillLatestCompletedTrip();
                    LoadTripHistory();
                    break;
                case "INSUFFICIENT_BALANCE":
                    MessageBox.Show("Insufficient card balance. Please top up.",
                        "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case "NO_CARD_FOUND":
                    MessageBox.Show("No card linked to your account.",
                        "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case "TRIP_NOT_COMPLETED":
                    MessageBox.Show("This trip is not completed yet.",
                        "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private void grbPayment_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (conn.State == ConnectionState.Open)
                conn.Close();

            new LoginForm().Show();
            this.Close();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}