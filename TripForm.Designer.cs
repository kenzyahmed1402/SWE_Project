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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_trip_id = new System.Windows.Forms.TextBox();
            this.txt_BaseFare = new System.Windows.Forms.TextBox();
            this.txt_WaitingFare = new System.Windows.Forms.TextBox();
            this.txt_totalFare = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.CardBalance_txt = new System.Windows.Forms.TextBox();
            this.btn_Pay = new System.Windows.Forms.Button();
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
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(29, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pickup Location";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // PickUpCombo
            // 
            this.PickUpCombo.FormattingEnabled = true;
            this.PickUpCombo.Location = new System.Drawing.Point(33, 59);
            this.PickUpCombo.Margin = new System.Windows.Forms.Padding(4);
            this.PickUpCombo.Name = "PickUpCombo";
            this.PickUpCombo.Size = new System.Drawing.Size(225, 28);
            this.PickUpCombo.TabIndex = 1;
            this.PickUpCombo.SelectedIndexChanged += new System.EventHandler(this.PickUpCombo_SelectedIndexChanged_1);
            this.PickUpCombo.Click += new System.EventHandler(this.PickUpCombo_SelectedIndexChanged_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(29, 137);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Destination";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // DestinationCombo
            // 
            this.DestinationCombo.FormattingEnabled = true;
            this.DestinationCombo.Location = new System.Drawing.Point(33, 176);
            this.DestinationCombo.Margin = new System.Windows.Forms.Padding(4);
            this.DestinationCombo.Name = "DestinationCombo";
            this.DestinationCombo.Size = new System.Drawing.Size(225, 28);
            this.DestinationCombo.TabIndex = 3;
            this.DestinationCombo.SelectedIndexChanged += new System.EventHandler(this.DestinationCombo_SelectedIndexChanged_1);
            this.DestinationCombo.Click += new System.EventHandler(this.DestinationCombo_SelectedIndexChanged_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(29, 273);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(226, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Estimated Base Fare";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // BookBtn
            // 
            this.BookBtn.Location = new System.Drawing.Point(224, 346);
            this.BookBtn.Margin = new System.Windows.Forms.Padding(4);
            this.BookBtn.Name = "BookBtn";
            this.BookBtn.Size = new System.Drawing.Size(327, 44);
            this.BookBtn.TabIndex = 7;
            this.BookBtn.Text = "Confirm Request";
            this.BookBtn.UseVisualStyleBackColor = true;
            this.BookBtn.Click += new System.EventHandler(this.BookBtn_Click_1);
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(224, 424);
            this.CancelBtn.Margin = new System.Windows.Forms.Padding(4);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(327, 44);
            this.CancelBtn.TabIndex = 8;
            this.CancelBtn.Text = "Cancel Request";
            this.CancelBtn.UseVisualStyleBackColor = true;
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click_1);
            // 
            // TripsGrid
            // 
            this.TripsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TripsGrid.Location = new System.Drawing.Point(17, 538);
            this.TripsGrid.Margin = new System.Windows.Forms.Padding(4);
            this.TripsGrid.Name = "TripsGrid";
            this.TripsGrid.RowHeadersWidth = 51;
            this.TripsGrid.RowTemplate.Height = 26;
            this.TripsGrid.Size = new System.Drawing.Size(829, 248);
            this.TripsGrid.TabIndex = 14;
            this.TripsGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TripsGrid_CellContentClick);
            // 
            // BaseFare
            // 
            this.BaseFare.Location = new System.Drawing.Point(275, 272);
            this.BaseFare.Margin = new System.Windows.Forms.Padding(4);
            this.BaseFare.Name = "BaseFare";
            this.BaseFare.Size = new System.Drawing.Size(276, 26);
            this.BaseFare.TabIndex = 16;
            this.BaseFare.TextChanged += new System.EventHandler(this.BaseFare_TextChanged);
            // 
            // TripHist_label
            // 
            this.TripHist_label.AutoSize = true;
            this.TripHist_label.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TripHist_label.ForeColor = System.Drawing.SystemColors.ControlText;
            this.TripHist_label.Location = new System.Drawing.Point(12, 494);
            this.TripHist_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TripHist_label.Name = "TripHist_label";
            this.TripHist_label.Size = new System.Drawing.Size(152, 25);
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
            this.grpRatings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRatings.Location = new System.Drawing.Point(876, 39);
            this.grpRatings.Name = "grpRatings";
            this.grpRatings.Size = new System.Drawing.Size(698, 302);
            this.grpRatings.TabIndex = 18;
            this.grpRatings.TabStop = false;
            this.grpRatings.Text = "Rate the trip :";
            this.grpRatings.Enter += new System.EventHandler(this.grpRatings_Enter);
            // 
            // Save_btn
            // 
            this.Save_btn.Location = new System.Drawing.Point(552, 233);
            this.Save_btn.Name = "Save_btn";
            this.Save_btn.Size = new System.Drawing.Size(128, 56);
            this.Save_btn.TabIndex = 11;
            this.Save_btn.Text = "Save";
            this.Save_btn.UseVisualStyleBackColor = true;
            this.Save_btn.Click += new System.EventHandler(this.Save_btn_Click);
            // 
            // rbtn_3
            // 
            this.rbtn_3.AutoSize = true;
            this.rbtn_3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_3.Location = new System.Drawing.Point(322, 133);
            this.rbtn_3.Name = "rbtn_3";
            this.rbtn_3.Size = new System.Drawing.Size(48, 29);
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
            this.rbtn_4.Location = new System.Drawing.Point(395, 133);
            this.rbtn_4.Name = "rbtn_4";
            this.rbtn_4.Size = new System.Drawing.Size(48, 29);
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
            this.rbtn_5.Location = new System.Drawing.Point(458, 133);
            this.rbtn_5.Name = "rbtn_5";
            this.rbtn_5.Size = new System.Drawing.Size(48, 29);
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
            this.rbtn_2.Location = new System.Drawing.Point(249, 133);
            this.rbtn_2.Name = "rbtn_2";
            this.rbtn_2.Size = new System.Drawing.Size(48, 29);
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
            this.rbtn_1.Location = new System.Drawing.Point(178, 133);
            this.rbtn_1.Name = "rbtn_1";
            this.rbtn_1.Size = new System.Drawing.Size(48, 29);
            this.rbtn_1.TabIndex = 6;
            this.rbtn_1.TabStop = true;
            this.rbtn_1.Text = "1";
            this.rbtn_1.UseVisualStyleBackColor = true;
            this.rbtn_1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // Complaint_txt
            // 
            this.Complaint_txt.Location = new System.Drawing.Point(226, 198);
            this.Complaint_txt.Name = "Complaint_txt";
            this.Complaint_txt.Size = new System.Drawing.Size(246, 35);
            this.Complaint_txt.TabIndex = 5;
            this.Complaint_txt.TextChanged += new System.EventHandler(this.Complaint_txt_TextChanged);
            // 
            // TripId_txt
            // 
            this.TripId_txt.Location = new System.Drawing.Point(228, 49);
            this.TripId_txt.Name = "TripId_txt";
            this.TripId_txt.Size = new System.Drawing.Size(246, 35);
            this.TripId_txt.TabIndex = 3;
            this.TripId_txt.TextChanged += new System.EventHandler(this.TripId_txt_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 213);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Complaint :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(33, 135);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "Rating Value :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Trip ID :";
            // 
            // grbPayment
            // 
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
            this.grbPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbPayment.ForeColor = System.Drawing.Color.Black;
            this.grbPayment.Location = new System.Drawing.Point(901, 373);
            this.grbPayment.Name = "grbPayment";
            this.grbPayment.Size = new System.Drawing.Size(687, 451);
            this.grbPayment.TabIndex = 19;
            this.grbPayment.TabStop = false;
            this.grbPayment.Text = "PAYMENT";
            this.grbPayment.Enter += new System.EventHandler(this.grbPayment_Enter);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(105, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Trip ID :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(109, 122);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 20);
            this.label8.TabIndex = 1;
            this.label8.Text = "Base Fare :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(105, 187);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(121, 20);
            this.label9.TabIndex = 2;
            this.label9.Text = "Waiting Fare :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(105, 251);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "Total Fare :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(109, 228);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(547, 4);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txt_trip_id
            // 
            this.txt_trip_id.Location = new System.Drawing.Point(297, 49);
            this.txt_trip_id.Name = "txt_trip_id";
            this.txt_trip_id.Size = new System.Drawing.Size(194, 37);
            this.txt_trip_id.TabIndex = 6;
            this.txt_trip_id.TextChanged += new System.EventHandler(this.txt_trip_id_TextChanged);
            // 
            // txt_BaseFare
            // 
            this.txt_BaseFare.Location = new System.Drawing.Point(297, 114);
            this.txt_BaseFare.Name = "txt_BaseFare";
            this.txt_BaseFare.Size = new System.Drawing.Size(194, 37);
            this.txt_BaseFare.TabIndex = 7;
            this.txt_BaseFare.TextChanged += new System.EventHandler(this.txt_BaseFare_TextChanged);
            // 
            // txt_WaitingFare
            // 
            this.txt_WaitingFare.Location = new System.Drawing.Point(297, 175);
            this.txt_WaitingFare.Name = "txt_WaitingFare";
            this.txt_WaitingFare.Size = new System.Drawing.Size(194, 37);
            this.txt_WaitingFare.TabIndex = 8;
            this.txt_WaitingFare.TextChanged += new System.EventHandler(this.txt_WaitingFare_TextChanged);
            // 
            // txt_totalFare
            // 
            this.txt_totalFare.Location = new System.Drawing.Point(297, 238);
            this.txt_totalFare.Name = "txt_totalFare";
            this.txt_totalFare.Size = new System.Drawing.Size(194, 37);
            this.txt_totalFare.TabIndex = 9;
            this.txt_totalFare.TextChanged += new System.EventHandler(this.txt_totalFare_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LawnGreen;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.CardBalance_txt);
            this.panel2.Controls.Add(this.label11);
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(109, 298);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(423, 56);
            this.panel2.TabIndex = 10;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(13, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(142, 25);
            this.label11.TabIndex = 0;
            this.label11.Text = "Card Balance :";
            // 
            // CardBalance_txt
            // 
            this.CardBalance_txt.Location = new System.Drawing.Point(188, 9);
            this.CardBalance_txt.Name = "CardBalance_txt";
            this.CardBalance_txt.Size = new System.Drawing.Size(194, 37);
            this.CardBalance_txt.TabIndex = 1;
            this.CardBalance_txt.TextChanged += new System.EventHandler(this.CardBalance_txt_TextChanged);
            // 
            // btn_Pay
            // 
            this.btn_Pay.Location = new System.Drawing.Point(203, 378);
            this.btn_Pay.Name = "btn_Pay";
            this.btn_Pay.Size = new System.Drawing.Size(248, 43);
            this.btn_Pay.TabIndex = 11;
            this.btn_Pay.Text = "Pay";
            this.btn_Pay.UseVisualStyleBackColor = true;
            this.btn_Pay.Click += new System.EventHandler(this.btn_Pay_Click);
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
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
            this.Margin = new System.Windows.Forms.Padding(4);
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
    }
}