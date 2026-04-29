namespace SWE_Project
{
    partial class DriverFormDM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpTrips = new System.Windows.Forms.GroupBox();
            this.dgvFilteredTrips = new System.Windows.Forms.DataGridView();
            this.btnLoadTrips = new System.Windows.Forms.Button();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.status = new System.Windows.Forms.Label();
            this.grpDriverRatings = new System.Windows.Forms.GroupBox();
            this.btnLoadRatings = new System.Windows.Forms.Button();
            this.dgvRatings = new System.Windows.Forms.DataGridView();
            this.grpIncTrips = new System.Windows.Forms.GroupBox();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.BtnDecline = new System.Windows.Forms.Button();
            this.BtnAccept = new System.Windows.Forms.Button();
            this.grpProfile = new System.Windows.Forms.GroupBox();
            this.grpDriver = new System.Windows.Forms.GroupBox();
            this.dgvDriver = new System.Windows.Forms.DataGridView();
            this.btnViewProfile = new System.Windows.Forms.Button();
            this.grpUdpateStatus = new System.Windows.Forms.GroupBox();
            this.btn_UpdateStatus = new System.Windows.Forms.Button();
            this.cmbStatusUpdate = new System.Windows.Forms.ComboBox();
            this.Status_label = new System.Windows.Forms.Label();
            this.TripId_txt = new System.Windows.Forms.TextBox();
            this.Trip_label = new System.Windows.Forms.Label();
            this.grpAvailability = new System.Windows.Forms.GroupBox();
            this.radioBtn_no = new System.Windows.Forms.RadioButton();
            this.radioBtn_yes = new System.Windows.Forms.RadioButton();
            this.btn_Save = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.grpTrips.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilteredTrips)).BeginInit();
            this.grpDriverRatings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatings)).BeginInit();
            this.grpIncTrips.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.grpProfile.SuspendLayout();
            this.grpDriver.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriver)).BeginInit();
            this.grpUdpateStatus.SuspendLayout();
            this.grpAvailability.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTrips
            // 
            this.grpTrips.Controls.Add(this.dgvFilteredTrips);
            this.grpTrips.Controls.Add(this.btnLoadTrips);
            this.grpTrips.Controls.Add(this.cmbStatusFilter);
            this.grpTrips.Controls.Add(this.status);
            this.grpTrips.Location = new System.Drawing.Point(19, 279);
            this.grpTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpTrips.Name = "grpTrips";
            this.grpTrips.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpTrips.Size = new System.Drawing.Size(562, 262);
            this.grpTrips.TabIndex = 0;
            this.grpTrips.TabStop = false;
            this.grpTrips.Text = "Filter My Trips by Status";
            this.grpTrips.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // dgvFilteredTrips
            // 
            this.dgvFilteredTrips.AllowUserToAddRows = false;
            this.dgvFilteredTrips.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFilteredTrips.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvFilteredTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFilteredTrips.Location = new System.Drawing.Point(22, 94);
            this.dgvFilteredTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvFilteredTrips.Name = "dgvFilteredTrips";
            this.dgvFilteredTrips.ReadOnly = true;
            this.dgvFilteredTrips.RowHeadersWidth = 62;
            this.dgvFilteredTrips.RowTemplate.Height = 28;
            this.dgvFilteredTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFilteredTrips.Size = new System.Drawing.Size(530, 156);
            this.dgvFilteredTrips.TabIndex = 3;
            this.dgvFilteredTrips.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnLoadTrips
            // 
            this.btnLoadTrips.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnLoadTrips.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnLoadTrips.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btnLoadTrips.Location = new System.Drawing.Point(253, 46);
            this.btnLoadTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLoadTrips.Name = "btnLoadTrips";
            this.btnLoadTrips.Size = new System.Drawing.Size(91, 36);
            this.btnLoadTrips.TabIndex = 2;
            this.btnLoadTrips.Text = "\tLoad Trips";
            this.btnLoadTrips.UseVisualStyleBackColor = false;
            this.btnLoadTrips.Click += new System.EventHandler(this.btnLoadTrips_Click);
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(107, 50);
            this.cmbStatusFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(125, 31);
            this.cmbStatusFilter.TabIndex = 1;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Location = new System.Drawing.Point(19, 54);
            this.status.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(75, 23);
            this.status.TabIndex = 0;
            this.status.Text = "Status :";
            this.status.Click += new System.EventHandler(this.status_Click);
            // 
            // grpDriverRatings
            // 
            this.grpDriverRatings.Controls.Add(this.btnLoadRatings);
            this.grpDriverRatings.Controls.Add(this.dgvRatings);
            this.grpDriverRatings.Location = new System.Drawing.Point(19, 546);
            this.grpDriverRatings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDriverRatings.Name = "grpDriverRatings";
            this.grpDriverRatings.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDriverRatings.Size = new System.Drawing.Size(562, 205);
            this.grpDriverRatings.TabIndex = 2;
            this.grpDriverRatings.TabStop = false;
            this.grpDriverRatings.Text = "My Ratings";
            this.grpDriverRatings.Enter += new System.EventHandler(this.grpDriverRatings_Enter);
            // 
            // btnLoadRatings
            // 
            this.btnLoadRatings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnLoadRatings.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnLoadRatings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btnLoadRatings.Location = new System.Drawing.Point(161, 20);
            this.btnLoadRatings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLoadRatings.Name = "btnLoadRatings";
            this.btnLoadRatings.Size = new System.Drawing.Size(236, 38);
            this.btnLoadRatings.TabIndex = 1;
            this.btnLoadRatings.Text = "Load Ratings";
            this.btnLoadRatings.UseVisualStyleBackColor = false;
            this.btnLoadRatings.Click += new System.EventHandler(this.btnLoadRatings_Click);
            // 
            // dgvRatings
            // 
            this.dgvRatings.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvRatings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRatings.Location = new System.Drawing.Point(16, 74);
            this.dgvRatings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvRatings.Name = "dgvRatings";
            this.dgvRatings.RowHeadersWidth = 62;
            this.dgvRatings.RowTemplate.Height = 28;
            this.dgvRatings.Size = new System.Drawing.Size(538, 111);
            this.dgvRatings.TabIndex = 0;
            this.dgvRatings.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_2);
            // 
            // grpIncTrips
            // 
            this.grpIncTrips.Controls.Add(this.dgvPending);
            this.grpIncTrips.Controls.Add(this.BtnDecline);
            this.grpIncTrips.Controls.Add(this.BtnAccept);
            this.grpIncTrips.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grpIncTrips.Location = new System.Drawing.Point(148, 281);
            this.grpIncTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpIncTrips.Name = "grpIncTrips";
            this.grpIncTrips.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpIncTrips.Size = new System.Drawing.Size(630, 299);
            this.grpIncTrips.TabIndex = 3;
            this.grpIncTrips.TabStop = false;
            this.grpIncTrips.Text = "Incoming Trips";
            this.grpIncTrips.Enter += new System.EventHandler(this.grpIncTrips_Enter);
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Location = new System.Drawing.Point(27, 33);
            this.dgvPending.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.RowHeadersWidth = 62;
            this.dgvPending.RowTemplate.Height = 28;
            this.dgvPending.Size = new System.Drawing.Size(586, 191);
            this.dgvPending.TabIndex = 8;
            this.dgvPending.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellContentClick);
            // 
            // BtnDecline
            // 
            this.BtnDecline.BackColor = System.Drawing.Color.Maroon;
            this.BtnDecline.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.BtnDecline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.BtnDecline.Location = new System.Drawing.Point(327, 242);
            this.BtnDecline.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtnDecline.Name = "BtnDecline";
            this.BtnDecline.Size = new System.Drawing.Size(117, 42);
            this.BtnDecline.TabIndex = 7;
            this.BtnDecline.Text = "Decline";
            this.BtnDecline.UseVisualStyleBackColor = false;
            this.BtnDecline.Click += new System.EventHandler(this.BtnDecline_Click);
            // 
            // BtnAccept
            // 
            this.BtnAccept.BackColor = System.Drawing.Color.Green;
            this.BtnAccept.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.BtnAccept.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.BtnAccept.Location = new System.Drawing.Point(177, 242);
            this.BtnAccept.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtnAccept.Name = "BtnAccept";
            this.BtnAccept.Size = new System.Drawing.Size(117, 42);
            this.BtnAccept.TabIndex = 6;
            this.BtnAccept.Text = "Accept";
            this.BtnAccept.UseVisualStyleBackColor = false;
            this.BtnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // grpProfile
            // 
            this.grpProfile.Controls.Add(this.grpDriver);
            this.grpProfile.Controls.Add(this.grpTrips);
            this.grpProfile.Controls.Add(this.grpDriverRatings);
            this.grpProfile.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grpProfile.Location = new System.Drawing.Point(1031, 61);
            this.grpProfile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpProfile.Name = "grpProfile";
            this.grpProfile.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpProfile.Size = new System.Drawing.Size(586, 789);
            this.grpProfile.TabIndex = 4;
            this.grpProfile.TabStop = false;
            this.grpProfile.Text = "Profile View";
            this.grpProfile.Enter += new System.EventHandler(this.groupBox1_Enter_1);
            // 
            // grpDriver
            // 
            this.grpDriver.Controls.Add(this.dgvDriver);
            this.grpDriver.Location = new System.Drawing.Point(19, 20);
            this.grpDriver.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDriver.Name = "grpDriver";
            this.grpDriver.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDriver.Size = new System.Drawing.Size(583, 254);
            this.grpDriver.TabIndex = 3;
            this.grpDriver.TabStop = false;
            this.grpDriver.Text = "Driver Profile (Edit and Save)";
            this.grpDriver.Enter += new System.EventHandler(this.grpDriver_Enter_1);
            // 
            // dgvDriver
            // 
            this.dgvDriver.AllowUserToAddRows = false;
            this.dgvDriver.AllowUserToDeleteRows = false;
            this.dgvDriver.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDriver.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvDriver.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDriver.Location = new System.Drawing.Point(16, 28);
            this.dgvDriver.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDriver.Name = "dgvDriver";
            this.dgvDriver.RowHeadersWidth = 62;
            this.dgvDriver.RowTemplate.Height = 28;
            this.dgvDriver.Size = new System.Drawing.Size(530, 211);
            this.dgvDriver.TabIndex = 2;
            this.dgvDriver.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDriver_CellContentClick);
            // 
            // btnViewProfile
            // 
            this.btnViewProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnViewProfile.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnViewProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btnViewProfile.Location = new System.Drawing.Point(148, 61);
            this.btnViewProfile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewProfile.Name = "btnViewProfile";
            this.btnViewProfile.Size = new System.Drawing.Size(157, 46);
            this.btnViewProfile.TabIndex = 5;
            this.btnViewProfile.Text = "View Profile";
            this.btnViewProfile.UseVisualStyleBackColor = false;
            this.btnViewProfile.Click += new System.EventHandler(this.btnViewProfile_Click);
            // 
            // grpUdpateStatus
            // 
            this.grpUdpateStatus.Controls.Add(this.btn_UpdateStatus);
            this.grpUdpateStatus.Controls.Add(this.cmbStatusUpdate);
            this.grpUdpateStatus.Controls.Add(this.Status_label);
            this.grpUdpateStatus.Controls.Add(this.TripId_txt);
            this.grpUdpateStatus.Controls.Add(this.Trip_label);
            this.grpUdpateStatus.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grpUdpateStatus.Location = new System.Drawing.Point(148, 607);
            this.grpUdpateStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpUdpateStatus.Name = "grpUdpateStatus";
            this.grpUdpateStatus.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpUdpateStatus.Size = new System.Drawing.Size(630, 248);
            this.grpUdpateStatus.TabIndex = 6;
            this.grpUdpateStatus.TabStop = false;
            this.grpUdpateStatus.Text = "Update Trip Status";
            // 
            // btn_UpdateStatus
            // 
            this.btn_UpdateStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btn_UpdateStatus.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btn_UpdateStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btn_UpdateStatus.Location = new System.Drawing.Point(355, 65);
            this.btn_UpdateStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_UpdateStatus.Name = "btn_UpdateStatus";
            this.btn_UpdateStatus.Size = new System.Drawing.Size(152, 40);
            this.btn_UpdateStatus.TabIndex = 4;
            this.btn_UpdateStatus.Text = "Update Status";
            this.btn_UpdateStatus.UseVisualStyleBackColor = false;
            this.btn_UpdateStatus.Click += new System.EventHandler(this.btn_UpdateStatus_Click);
            // 
            // cmbStatusUpdate
            // 
            this.cmbStatusUpdate.FormattingEnabled = true;
            this.cmbStatusUpdate.Location = new System.Drawing.Point(125, 89);
            this.cmbStatusUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbStatusUpdate.Name = "cmbStatusUpdate";
            this.cmbStatusUpdate.Size = new System.Drawing.Size(163, 31);
            this.cmbStatusUpdate.TabIndex = 3;
            this.cmbStatusUpdate.SelectedIndexChanged += new System.EventHandler(this.cmbStatusUpdate_SelectedIndexChanged);
            // 
            // Status_label
            // 
            this.Status_label.AutoSize = true;
            this.Status_label.Location = new System.Drawing.Point(23, 95);
            this.Status_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Status_label.Name = "Status_label";
            this.Status_label.Size = new System.Drawing.Size(75, 23);
            this.Status_label.TabIndex = 2;
            this.Status_label.Text = "Status :";
            // 
            // TripId_txt
            // 
            this.TripId_txt.Location = new System.Drawing.Point(125, 47);
            this.TripId_txt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.TripId_txt.Name = "TripId_txt";
            this.TripId_txt.Size = new System.Drawing.Size(169, 31);
            this.TripId_txt.TabIndex = 1;
            this.TripId_txt.TextChanged += new System.EventHandler(this.TripId_txt_TextChanged);
            // 
            // Trip_label
            // 
            this.Trip_label.AutoSize = true;
            this.Trip_label.Location = new System.Drawing.Point(20, 50);
            this.Trip_label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Trip_label.Name = "Trip_label";
            this.Trip_label.Size = new System.Drawing.Size(82, 23);
            this.Trip_label.TabIndex = 0;
            this.Trip_label.Text = "Trip ID :";
            this.Trip_label.Click += new System.EventHandler(this.Trip_label_Click);
            // 
            // grpAvailability
            // 
            this.grpAvailability.Controls.Add(this.radioBtn_no);
            this.grpAvailability.Controls.Add(this.radioBtn_yes);
            this.grpAvailability.Controls.Add(this.btn_Save);
            this.grpAvailability.Controls.Add(this.label1);
            this.grpAvailability.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grpAvailability.Location = new System.Drawing.Point(148, 120);
            this.grpAvailability.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpAvailability.Name = "grpAvailability";
            this.grpAvailability.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpAvailability.Size = new System.Drawing.Size(655, 157);
            this.grpAvailability.TabIndex = 7;
            this.grpAvailability.TabStop = false;
            this.grpAvailability.Text = "Toggle Availability";
            this.grpAvailability.Enter += new System.EventHandler(this.grpAvailability_Enter);
            // 
            // radioBtn_no
            // 
            this.radioBtn_no.AutoSize = true;
            this.radioBtn_no.Location = new System.Drawing.Point(296, 52);
            this.radioBtn_no.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.radioBtn_no.Name = "radioBtn_no";
            this.radioBtn_no.Size = new System.Drawing.Size(55, 27);
            this.radioBtn_no.TabIndex = 12;
            this.radioBtn_no.TabStop = true;
            this.radioBtn_no.Text = "No";
            this.radioBtn_no.UseVisualStyleBackColor = true;
            this.radioBtn_no.CheckedChanged += new System.EventHandler(this.radioBtn_no_CheckedChanged);
            // 
            // radioBtn_yes
            // 
            this.radioBtn_yes.AutoSize = true;
            this.radioBtn_yes.Location = new System.Drawing.Point(194, 52);
            this.radioBtn_yes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.radioBtn_yes.Name = "radioBtn_yes";
            this.radioBtn_yes.Size = new System.Drawing.Size(60, 27);
            this.radioBtn_yes.TabIndex = 11;
            this.radioBtn_yes.TabStop = true;
            this.radioBtn_yes.Text = "Yes";
            this.radioBtn_yes.UseVisualStyleBackColor = true;
            this.radioBtn_yes.CheckedChanged += new System.EventHandler(this.radioBtn_yes_CheckedChanged);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btn_Save.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btn_Save.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btn_Save.Location = new System.Drawing.Point(444, 45);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(116, 34);
            this.btn_Save.TabIndex = 10;
            this.btn_Save.Text = "Save";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 52);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Available ?";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.button1.Location = new System.Drawing.Point(1456, 866);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 50);
            this.button1.TabIndex = 21;
            this.button1.Text = "Log Out";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // DriverFormDM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1787, 928);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.grpAvailability);
            this.Controls.Add(this.grpUdpateStatus);
            this.Controls.Add(this.btnViewProfile);
            this.Controls.Add(this.grpProfile);
            this.Controls.Add(this.grpIncTrips);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DriverFormDM";
            this.Text = "DriverFormDM";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DriverFormDM_Load);
            this.grpTrips.ResumeLayout(false);
            this.grpTrips.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilteredTrips)).EndInit();
            this.grpDriverRatings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatings)).EndInit();
            this.grpIncTrips.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.grpProfile.ResumeLayout(false);
            this.grpDriver.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriver)).EndInit();
            this.grpUdpateStatus.ResumeLayout(false);
            this.grpUdpateStatus.PerformLayout();
            this.grpAvailability.ResumeLayout(false);
            this.grpAvailability.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpTrips;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Button btnLoadTrips;
        private System.Windows.Forms.DataGridView dgvFilteredTrips;
        private System.Windows.Forms.GroupBox grpDriverRatings;
        private System.Windows.Forms.DataGridView dgvRatings;
        private System.Windows.Forms.Button btnLoadRatings;
        private System.Windows.Forms.GroupBox grpIncTrips;
        private System.Windows.Forms.Button BtnDecline;
        private System.Windows.Forms.Button BtnAccept;
        private System.Windows.Forms.GroupBox grpProfile;
        private System.Windows.Forms.GroupBox grpDriver;
        private System.Windows.Forms.DataGridView dgvDriver;
        private System.Windows.Forms.Button btnViewProfile;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.GroupBox grpUdpateStatus;
        private System.Windows.Forms.TextBox TripId_txt;
        private System.Windows.Forms.Label Trip_label;
        private System.Windows.Forms.Button btn_UpdateStatus;
        private System.Windows.Forms.ComboBox cmbStatusUpdate;
        private System.Windows.Forms.Label Status_label;
        private System.Windows.Forms.GroupBox grpAvailability;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.RadioButton radioBtn_no;
        private System.Windows.Forms.RadioButton radioBtn_yes;
        private System.Windows.Forms.Button button1;
    }
}