namespace SWE_Project
{
    partial class TripForm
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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.PickUpCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.DestinationCombo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BookBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.TripsGrid = new System.Windows.Forms.DataGridView();
            this.BaseFare = new System.Windows.Forms.TextBox();
            this.TripHist_label = new System.Windows.Forms.Label();
            this.grpRatings = new System.Windows.Forms.GroupBox();
            this.Save_btn = new System.Windows.Forms.Button();
            this.rbtn_3 = new System.Windows.Forms.RadioButton();
            this.rbtn_4 = new System.Windows.Forms.RadioButton();
            this.rbtn_5 = new System.Windows.Forms.RadioButton();
            this.rbtn_2 = new System.Windows.Forms.RadioButton();
            this.rbtn_1 = new System.Windows.Forms.RadioButton();
            this.Complaint_txt = new System.Windows.Forms.TextBox();
            this.TripId_txt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.grbPayment = new System.Windows.Forms.GroupBox();
            this.txt_CancelFee = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btn_Pay = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CardBalance_txt = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_totalFare = new System.Windows.Forms.TextBox();
            this.txt_WaitingFare = new System.Windows.Forms.TextBox();
            this.txt_BaseFare = new System.Windows.Forms.TextBox();
            this.txt_trip_id = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.TripsGrid)).BeginInit();
            this.grpRatings.SuspendLayout();
            this.grbPayment.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.label1.Location = new System.Drawing.Point(23, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pickup Location";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // PickUpCombo
            // 
            this.PickUpCombo.FormattingEnabled = true;
            this.PickUpCombo.Location = new System.Drawing.Point(26, 47);
            this.PickUpCombo.Name = "PickUpCombo";
            this.PickUpCombo.Size = new System.Drawing.Size(176, 24);
            this.PickUpCombo.TabIndex = 1;
            this.PickUpCombo.SelectedIndexChanged += new System.EventHandler(this.PickUpCombo_SelectedIndexChanged_1);
            this.PickUpCombo.Click += new System.EventHandler(this.PickUpCombo_SelectedIndexChanged_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.label2.Location = new System.Drawing.Point(23, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Destination";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // DestinationCombo
            // 
            this.DestinationCombo.FormattingEnabled = true;
            this.DestinationCombo.Location = new System.Drawing.Point(26, 141);
            this.DestinationCombo.Name = "DestinationCombo";
            this.DestinationCombo.Size = new System.Drawing.Size(176, 24);
            this.DestinationCombo.TabIndex = 3;
            this.DestinationCombo.SelectedIndexChanged += new System.EventHandler(this.DestinationCombo_SelectedIndexChanged_1);
            this.DestinationCombo.Click += new System.EventHandler(this.DestinationCombo_SelectedIndexChanged_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.label3.Location = new System.Drawing.Point(23, 218);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Estimated Base Fare";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // BookBtn
            // 
            this.BookBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.BookBtn.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.BookBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.BookBtn.Location = new System.Drawing.Point(174, 277);
            this.BookBtn.Name = "BookBtn";
            this.BookBtn.Size = new System.Drawing.Size(254, 40);
            this.BookBtn.TabIndex = 7;
            this.BookBtn.Text = "Confirm Request";
            this.BookBtn.UseVisualStyleBackColor = false;
            this.BookBtn.Click += new System.EventHandler(this.BookBtn_Click_1);
            // 
            // CancelBtn
            // 
            this.CancelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.CancelBtn.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.CancelBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.CancelBtn.Location = new System.Drawing.Point(174, 339);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(254, 41);
            this.CancelBtn.TabIndex = 8;
            this.CancelBtn.Text = "Cancel Request";
            this.CancelBtn.UseVisualStyleBackColor = false;
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click_1);
            // 
            // TripsGrid
            // 
            this.TripsGrid.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.TripsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TripsGrid.Location = new System.Drawing.Point(11, 475);
            this.TripsGrid.Name = "TripsGrid";
            this.TripsGrid.RowHeadersWidth = 51;
            this.TripsGrid.RowTemplate.Height = 26;
            this.TripsGrid.Size = new System.Drawing.Size(645, 255);
            this.TripsGrid.TabIndex = 14;
            this.TripsGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TripsGrid_CellContentClick);
            // 
            // BaseFare
            // 
            this.BaseFare.Location = new System.Drawing.Point(236, 218);
            this.BaseFare.Name = "BaseFare";
            this.BaseFare.Size = new System.Drawing.Size(216, 24);
            this.BaseFare.TabIndex = 16;
            this.BaseFare.TextChanged += new System.EventHandler(this.BaseFare_TextChanged);
            // 
            // TripHist_label
            // 
            this.TripHist_label.AutoSize = true;
            this.TripHist_label.Font = new System.Drawing.Font("Cambria", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TripHist_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.TripHist_label.Location = new System.Drawing.Point(21, 430);
            this.TripHist_label.Name = "TripHist_label";
            this.TripHist_label.Size = new System.Drawing.Size(159, 28);
            this.TripHist_label.TabIndex = 17;
            this.TripHist_label.Text = "Trips History ";
            this.TripHist_label.Click += new System.EventHandler(this.TripHist_label_Click);
            // 
            // grpRatings
            // 
            this.grpRatings.Controls.Add(this.Save_btn);
            this.grpRatings.Controls.Add(this.rbtn_3);
            this.grpRatings.Controls.Add(this.rbtn_4);
            this.grpRatings.Controls.Add(this.rbtn_5);
            this.grpRatings.Controls.Add(this.rbtn_2);
            this.grpRatings.Controls.Add(this.rbtn_1);
            this.grpRatings.Controls.Add(this.Complaint_txt);
            this.grpRatings.Controls.Add(this.TripId_txt);
            this.grpRatings.Controls.Add(this.label6);
            this.grpRatings.Controls.Add(this.label5);
            this.grpRatings.Controls.Add(this.label4);
            this.grpRatings.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grpRatings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.grpRatings.Location = new System.Drawing.Point(681, 31);
            this.grpRatings.Margin = new System.Windows.Forms.Padding(2);
            this.grpRatings.Name = "grpRatings";
            this.grpRatings.Padding = new System.Windows.Forms.Padding(2);
            this.grpRatings.Size = new System.Drawing.Size(543, 242);
            this.grpRatings.TabIndex = 18;
            this.grpRatings.TabStop = false;
            this.grpRatings.Text = "Rate the trip :";
            this.grpRatings.Enter += new System.EventHandler(this.grpRatings_Enter);
            // 
            // Save_btn
            // 
            this.Save_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Save_btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Save_btn.Location = new System.Drawing.Point(429, 186);
            this.Save_btn.Margin = new System.Windows.Forms.Padding(2);
            this.Save_btn.Name = "Save_btn";
            this.Save_btn.Size = new System.Drawing.Size(100, 45);
            this.Save_btn.TabIndex = 11;
            this.Save_btn.Text = "Save";
            this.Save_btn.UseVisualStyleBackColor = false;
            this.Save_btn.Click += new System.EventHandler(this.Save_btn_Click);
            // 
            // rbtn_3
            // 
            this.rbtn_3.AutoSize = true;
            this.rbtn_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_3.Location = new System.Drawing.Point(292, 108);
            this.rbtn_3.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_3.Name = "rbtn_3";
            this.rbtn_3.Size = new System.Drawing.Size(39, 24);
            this.rbtn_3.TabIndex = 10;
            this.rbtn_3.TabStop = true;
            this.rbtn_3.Text = "3";
            this.rbtn_3.UseVisualStyleBackColor = true;
            this.rbtn_3.CheckedChanged += new System.EventHandler(this.rbtn_3_CheckedChanged);
            // 
            // rbtn_4
            // 
            this.rbtn_4.AutoSize = true;
            this.rbtn_4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_4.Location = new System.Drawing.Point(349, 108);
            this.rbtn_4.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_4.Name = "rbtn_4";
            this.rbtn_4.Size = new System.Drawing.Size(39, 24);
            this.rbtn_4.TabIndex = 9;
            this.rbtn_4.TabStop = true;
            this.rbtn_4.Text = "4";
            this.rbtn_4.UseVisualStyleBackColor = true;
            this.rbtn_4.CheckedChanged += new System.EventHandler(this.rbtn_4_CheckedChanged);
            // 
            // rbtn_5
            // 
            this.rbtn_5.AutoSize = true;
            this.rbtn_5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_5.Location = new System.Drawing.Point(398, 108);
            this.rbtn_5.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_5.Name = "rbtn_5";
            this.rbtn_5.Size = new System.Drawing.Size(39, 24);
            this.rbtn_5.TabIndex = 8;
            this.rbtn_5.TabStop = true;
            this.rbtn_5.Text = "5";
            this.rbtn_5.UseVisualStyleBackColor = true;
            this.rbtn_5.CheckedChanged += new System.EventHandler(this.rbtn_5_CheckedChanged);
            // 
            // rbtn_2
            // 
            this.rbtn_2.AutoSize = true;
            this.rbtn_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_2.Location = new System.Drawing.Point(236, 108);
            this.rbtn_2.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_2.Name = "rbtn_2";
            this.rbtn_2.Size = new System.Drawing.Size(39, 24);
            this.rbtn_2.TabIndex = 7;
            this.rbtn_2.TabStop = true;
            this.rbtn_2.Text = "2";
            this.rbtn_2.UseVisualStyleBackColor = true;
            this.rbtn_2.CheckedChanged += new System.EventHandler(this.rbtn_2_CheckedChanged);
            // 
            // rbtn_1
            // 
            this.rbtn_1.AutoSize = true;
            this.rbtn_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_1.Location = new System.Drawing.Point(180, 108);
            this.rbtn_1.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_1.Name = "rbtn_1";
            this.rbtn_1.Size = new System.Drawing.Size(39, 24);
            this.rbtn_1.TabIndex = 6;
            this.rbtn_1.TabStop = true;
            this.rbtn_1.Text = "1";
            this.rbtn_1.UseVisualStyleBackColor = true;
            this.rbtn_1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // Complaint_txt
            // 
            this.Complaint_txt.Location = new System.Drawing.Point(176, 158);
            this.Complaint_txt.Margin = new System.Windows.Forms.Padding(2);
            this.Complaint_txt.Name = "Complaint_txt";
            this.Complaint_txt.Size = new System.Drawing.Size(192, 31);
            this.Complaint_txt.TabIndex = 5;
            this.Complaint_txt.TextChanged += new System.EventHandler(this.Complaint_txt_TextChanged);
            // 
            // TripId_txt
            // 
            this.TripId_txt.Location = new System.Drawing.Point(177, 39);
            this.TripId_txt.Margin = new System.Windows.Forms.Padding(2);
            this.TripId_txt.Name = "TripId_txt";
            this.TripId_txt.Size = new System.Drawing.Size(192, 31);
            this.TripId_txt.TabIndex = 3;
            this.TripId_txt.TextChanged += new System.EventHandler(this.TripId_txt_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label6.Location = new System.Drawing.Point(26, 170);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 23);
            this.label6.TabIndex = 2;
            this.label6.Text = "Complaint :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label5.Location = new System.Drawing.Point(26, 107);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 23);
            this.label5.TabIndex = 1;
            this.label5.Text = "Rating Value :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label4.Location = new System.Drawing.Point(26, 47);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 23);
            this.label4.TabIndex = 0;
            this.label4.Text = "Trip ID :";
            // 
            // grbPayment
            // 
            this.grbPayment.Controls.Add(this.txt_CancelFee);
            this.grbPayment.Controls.Add(this.label12);
            this.grbPayment.Controls.Add(this.btn_Pay);
            this.grbPayment.Controls.Add(this.panel2);
            this.grbPayment.Controls.Add(this.txt_totalFare);
            this.grbPayment.Controls.Add(this.txt_WaitingFare);
            this.grbPayment.Controls.Add(this.txt_BaseFare);
            this.grbPayment.Controls.Add(this.txt_trip_id);
            this.grbPayment.Controls.Add(this.panel1);
            this.grbPayment.Controls.Add(this.label10);
            this.grbPayment.Controls.Add(this.label9);
            this.grbPayment.Controls.Add(this.label8);
            this.grbPayment.Controls.Add(this.label7);
            this.grbPayment.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.grbPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.grbPayment.Location = new System.Drawing.Point(701, 298);
            this.grbPayment.Margin = new System.Windows.Forms.Padding(2);
            this.grbPayment.Name = "grbPayment";
            this.grbPayment.Padding = new System.Windows.Forms.Padding(2);
            this.grbPayment.Size = new System.Drawing.Size(534, 432);
            this.grbPayment.TabIndex = 19;
            this.grbPayment.TabStop = false;
            this.grbPayment.Text = "PAYMENT";
            this.grbPayment.Enter += new System.EventHandler(this.grbPayment_Enter);
            // 
            // txt_CancelFee
            // 
            this.txt_CancelFee.Location = new System.Drawing.Point(265, 189);
            this.txt_CancelFee.Name = "txt_CancelFee";
            this.txt_CancelFee.Size = new System.Drawing.Size(152, 31);
            this.txt_CancelFee.TabIndex = 13;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label12.Location = new System.Drawing.Point(82, 197);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(165, 23);
            this.label12.TabIndex = 12;
            this.label12.Text = "Cancellation Fee :";
            // 
            // btn_Pay
            // 
            this.btn_Pay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btn_Pay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btn_Pay.Location = new System.Drawing.Point(193, 378);
            this.btn_Pay.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Pay.Name = "btn_Pay";
            this.btn_Pay.Size = new System.Drawing.Size(193, 34);
            this.btn_Pay.TabIndex = 11;
            this.btn_Pay.Text = "Pay";
            this.btn_Pay.UseVisualStyleBackColor = false;
            this.btn_Pay.Click += new System.EventHandler(this.btn_Pay_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Green;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.CardBalance_txt);
            this.panel2.Controls.Add(this.label11);
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(121, 311);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(329, 45);
            this.panel2.TabIndex = 10;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // CardBalance_txt
            // 
            this.CardBalance_txt.Location = new System.Drawing.Point(144, 9);
            this.CardBalance_txt.Margin = new System.Windows.Forms.Padding(2);
            this.CardBalance_txt.Name = "CardBalance_txt";
            this.CardBalance_txt.Size = new System.Drawing.Size(152, 31);
            this.CardBalance_txt.TabIndex = 1;
            this.CardBalance_txt.TextChanged += new System.EventHandler(this.CardBalance_txt_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.label11.Location = new System.Drawing.Point(2, 12);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 23);
            this.label11.TabIndex = 0;
            this.label11.Text = "Card Balance :";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // txt_totalFare
            // 
            this.txt_totalFare.Location = new System.Drawing.Point(265, 260);
            this.txt_totalFare.Margin = new System.Windows.Forms.Padding(2);
            this.txt_totalFare.Name = "txt_totalFare";
            this.txt_totalFare.Size = new System.Drawing.Size(152, 31);
            this.txt_totalFare.TabIndex = 9;
            this.txt_totalFare.TextChanged += new System.EventHandler(this.txt_totalFare_TextChanged);
            // 
            // txt_WaitingFare
            // 
            this.txt_WaitingFare.Location = new System.Drawing.Point(265, 142);
            this.txt_WaitingFare.Margin = new System.Windows.Forms.Padding(2);
            this.txt_WaitingFare.Name = "txt_WaitingFare";
            this.txt_WaitingFare.Size = new System.Drawing.Size(152, 31);
            this.txt_WaitingFare.TabIndex = 8;
            this.txt_WaitingFare.TextChanged += new System.EventHandler(this.txt_WaitingFare_TextChanged);
            // 
            // txt_BaseFare
            // 
            this.txt_BaseFare.Location = new System.Drawing.Point(265, 89);
            this.txt_BaseFare.Margin = new System.Windows.Forms.Padding(2);
            this.txt_BaseFare.Name = "txt_BaseFare";
            this.txt_BaseFare.Size = new System.Drawing.Size(152, 31);
            this.txt_BaseFare.TabIndex = 7;
            this.txt_BaseFare.TextChanged += new System.EventHandler(this.txt_BaseFare_TextChanged);
            // 
            // txt_trip_id
            // 
            this.txt_trip_id.Location = new System.Drawing.Point(265, 41);
            this.txt_trip_id.Margin = new System.Windows.Forms.Padding(2);
            this.txt_trip_id.Name = "txt_trip_id";
            this.txt_trip_id.Size = new System.Drawing.Size(152, 31);
            this.txt_trip_id.TabIndex = 6;
            this.txt_trip_id.TextChanged += new System.EventHandler(this.txt_trip_id_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(85, 250);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(425, 3);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label10.Location = new System.Drawing.Point(85, 268);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(109, 23);
            this.label10.TabIndex = 3;
            this.label10.Text = "Total Fare :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label9.Location = new System.Drawing.Point(82, 150);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(134, 23);
            this.label9.TabIndex = 2;
            this.label9.Text = "Waiting Fare :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label8.Location = new System.Drawing.Point(85, 98);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 23);
            this.label8.TabIndex = 1;
            this.label8.Text = "Base Fare :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label7.Location = new System.Drawing.Point(82, 53);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 23);
            this.label7.TabIndex = 0;
            this.label7.Text = "Trip ID :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.button1.Font = new System.Drawing.Font("Cambria", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.button1.Location = new System.Drawing.Point(1093, 735);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 45);
            this.button1.TabIndex = 20;
            this.button1.Text = "Log Out";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1496, 840);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.grbPayment);
            this.Controls.Add(this.grpRatings);
            this.Controls.Add(this.TripHist_label);
            this.Controls.Add(this.BaseFare);
            this.Controls.Add(this.TripsGrid);
            this.Controls.Add(this.CancelBtn);
            this.Controls.Add(this.BookBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DestinationCombo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.PickUpCombo);
            this.Controls.Add(this.label1);
            this.Name = "TripForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Uber App — Trip Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.TripForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TripsGrid)).EndInit();
            this.grpRatings.ResumeLayout(false);
            this.grpRatings.PerformLayout();
            this.grbPayment.ResumeLayout(false);
            this.grbPayment.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox PickUpCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox DestinationCombo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BookBtn;
        private System.Windows.Forms.Button CancelBtn;
        private System.Windows.Forms.DataGridView TripsGrid;
        private System.Windows.Forms.TextBox BaseFare;
        private System.Windows.Forms.Label TripHist_label;
        private System.Windows.Forms.GroupBox grpRatings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Complaint_txt;
        private System.Windows.Forms.TextBox TripId_txt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rbtn_1;
        private System.Windows.Forms.RadioButton rbtn_3;
        private System.Windows.Forms.RadioButton rbtn_4;
        private System.Windows.Forms.RadioButton rbtn_5;
        private System.Windows.Forms.RadioButton rbtn_2;
        private System.Windows.Forms.Button Save_btn;
        private System.Windows.Forms.GroupBox grbPayment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txt_BaseFare;
        private System.Windows.Forms.TextBox txt_trip_id;
        private System.Windows.Forms.TextBox txt_totalFare;
        private System.Windows.Forms.TextBox txt_WaitingFare;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_Pay;
        private System.Windows.Forms.TextBox CardBalance_txt;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_CancelFee;
        private System.Windows.Forms.Label label12;
    }
}