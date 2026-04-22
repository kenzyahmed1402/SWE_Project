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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PassengerSideBar = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.UserRole = new System.Windows.Forms.Label();
            this.UserName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.PickUpCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.DestinationCombo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BookBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.FilterTxt = new System.Windows.Forms.TextBox();
            this.FilterBtn = new System.Windows.Forms.Button();
            this.TripsGrid = new System.Windows.Forms.DataGridView();
            this.LoadHisBtn = new System.Windows.Forms.Button();
            this.BaseFare = new System.Windows.Forms.TextBox();
            this.menuStrip1.SuspendLayout();
            this.PassengerSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TripsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.formsToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(882, 28);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // formsToolStripMenuItem
            // 
            this.formsToolStripMenuItem.Name = "formsToolStripMenuItem";
            this.formsToolStripMenuItem.Size = new System.Drawing.Size(63, 24);
            this.formsToolStripMenuItem.Text = "Forms";
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // PassengerSideBar
            // 
            this.PassengerSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(37)))), ((int)(((byte)(53)))));
            this.PassengerSideBar.Controls.Add(this.groupBox1);
            this.PassengerSideBar.Controls.Add(this.UserRole);
            this.PassengerSideBar.Controls.Add(this.UserName);
            this.PassengerSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.PassengerSideBar.Location = new System.Drawing.Point(0, 28);
            this.PassengerSideBar.Name = "PassengerSideBar";
            this.PassengerSideBar.Size = new System.Drawing.Size(200, 871);
            this.PassengerSideBar.TabIndex = 11;
            // 
            // groupBox1
            // 
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Location = new System.Drawing.Point(3, 141);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(168, 150);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Book a Ride";
            // 
            // UserRole
            // 
            this.UserRole.AutoSize = true;
            this.UserRole.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.UserRole.Location = new System.Drawing.Point(25, 85);
            this.UserRole.Name = "UserRole";
            this.UserRole.Size = new System.Drawing.Size(70, 17);
            this.UserRole.TabIndex = 1;
            this.UserRole.Text = "Passenger";
            // 
            // UserName
            // 
            this.UserName.AutoSize = true;
            this.UserName.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.UserName.Location = new System.Drawing.Point(25, 38);
            this.UserName.Name = "UserName";
            this.UserName.Size = new System.Drawing.Size(57, 17);
            this.UserName.TabIndex = 0;
            this.UserName.Text = "Maryam";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(301, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pickup Location";
            // 
            // PickUpCombo
            // 
            this.PickUpCombo.FormattingEnabled = true;
            this.PickUpCombo.Location = new System.Drawing.Point(304, 139);
            this.PickUpCombo.Name = "PickUpCombo";
            this.PickUpCombo.Size = new System.Drawing.Size(176, 24);
            this.PickUpCombo.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(301, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "Destination";
            // 
            // DestinationCombo
            // 
            this.DestinationCombo.FormattingEnabled = true;
            this.DestinationCombo.Location = new System.Drawing.Point(304, 233);
            this.DestinationCombo.Name = "DestinationCombo";
            this.DestinationCombo.Size = new System.Drawing.Size(176, 24);
            this.DestinationCombo.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(301, 310);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(183, 21);
            this.label3.TabIndex = 4;
            this.label3.Text = "Estimated Base Fare";
            // 
            // BookBtn
            // 
            this.BookBtn.Location = new System.Drawing.Point(453, 369);
            this.BookBtn.Name = "BookBtn";
            this.BookBtn.Size = new System.Drawing.Size(254, 35);
            this.BookBtn.TabIndex = 7;
            this.BookBtn.Text = "Confirm Request";
            this.BookBtn.UseVisualStyleBackColor = true;
            // 
            // CancelBtn
            // 
            this.CancelBtn.Location = new System.Drawing.Point(453, 431);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Size = new System.Drawing.Size(254, 35);
            this.CancelBtn.TabIndex = 8;
            this.CancelBtn.Text = "Cancel Request";
            this.CancelBtn.UseVisualStyleBackColor = true;
            // 
            // FilterTxt
            // 
            this.FilterTxt.Location = new System.Drawing.Point(262, 600);
            this.FilterTxt.Name = "FilterTxt";
            this.FilterTxt.Size = new System.Drawing.Size(267, 24);
            this.FilterTxt.TabIndex = 12;
            // 
            // FilterBtn
            // 
            this.FilterBtn.Location = new System.Drawing.Point(596, 600);
            this.FilterBtn.Name = "FilterBtn";
            this.FilterBtn.Size = new System.Drawing.Size(75, 23);
            this.FilterBtn.TabIndex = 13;
            this.FilterBtn.Text = "Filter";
            this.FilterBtn.UseVisualStyleBackColor = true;
            // 
            // TripsGrid
            // 
            this.TripsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TripsGrid.Location = new System.Drawing.Point(262, 650);
            this.TripsGrid.Name = "TripsGrid";
            this.TripsGrid.RowHeadersWidth = 51;
            this.TripsGrid.RowTemplate.Height = 26;
            this.TripsGrid.Size = new System.Drawing.Size(267, 150);
            this.TripsGrid.TabIndex = 14;
            // 
            // LoadHisBtn
            // 
            this.LoadHisBtn.Location = new System.Drawing.Point(691, 601);
            this.LoadHisBtn.Name = "LoadHisBtn";
            this.LoadHisBtn.Size = new System.Drawing.Size(111, 23);
            this.LoadHisBtn.TabIndex = 15;
            this.LoadHisBtn.Text = "Load History";
            this.LoadHisBtn.UseVisualStyleBackColor = true;
            // 
            // BaseFare
            // 
            this.BaseFare.Location = new System.Drawing.Point(573, 314);
            this.BaseFare.Name = "BaseFare";
            this.BaseFare.Size = new System.Drawing.Size(100, 24);
            this.BaseFare.TabIndex = 16;
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 899);
            this.Controls.Add(this.BaseFare);
            this.Controls.Add(this.LoadHisBtn);
            this.Controls.Add(this.TripsGrid);
            this.Controls.Add(this.FilterBtn);
            this.Controls.Add(this.FilterTxt);
            this.Controls.Add(this.PassengerSideBar);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.CancelBtn);
            this.Controls.Add(this.BookBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DestinationCombo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.PickUpCombo);
            this.Controls.Add(this.label1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "TripForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Uber App — Trip Management";
            this.Load += new System.EventHandler(this.TripForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.PassengerSideBar.ResumeLayout(false);
            this.PassengerSideBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TripsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.Panel PassengerSideBar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label UserRole;
        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox PickUpCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox DestinationCombo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BookBtn;
        private System.Windows.Forms.Button CancelBtn;
        private System.Windows.Forms.TextBox FilterTxt;
        private System.Windows.Forms.Button FilterBtn;
        private System.Windows.Forms.DataGridView TripsGrid;
        private System.Windows.Forms.Button LoadHisBtn;
        private System.Windows.Forms.TextBox BaseFare;
    }
}