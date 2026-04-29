namespace SWE_Project
{
    partial class SignUpForm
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
            this.Email = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Name_txt = new System.Windows.Forms.TextBox();
            this.Password_txt = new System.Windows.Forms.TextBox();
            this.Email_txt = new System.Windows.Forms.TextBox();
            this.Role_txt = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.CardNo_text = new System.Windows.Forms.TextBox();
            this.CardNo_label = new System.Windows.Forms.Label();
            this.Phone_Txt = new System.Windows.Forms.TextBox();
            this.Phone_Label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Email.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Email.Location = new System.Drawing.Point(498, 342);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(115, 43);
            this.Email.TabIndex = 0;
            this.Email.Text = "Email";
            // 
            // password
            // 
            this.password.AutoSize = true;
            this.password.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.password.Location = new System.Drawing.Point(498, 414);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(180, 43);
            this.password.TabIndex = 1;
            this.password.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.label3.Location = new System.Drawing.Point(498, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 43);
            this.label3.TabIndex = 4;
            this.label3.Text = "Name ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.label2.Location = new System.Drawing.Point(498, 261);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 43);
            this.label2.TabIndex = 5;
            this.label2.Text = "Role";
            // 
            // Name_txt
            // 
            this.Name_txt.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name_txt.Location = new System.Drawing.Point(773, 196);
            this.Name_txt.Multiline = true;
            this.Name_txt.Name = "Name_txt";
            this.Name_txt.Size = new System.Drawing.Size(221, 43);
            this.Name_txt.TabIndex = 6;
            this.Name_txt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Password_txt
            // 
            this.Password_txt.Font = new System.Drawing.Font("Cambria", 12F);
            this.Password_txt.Location = new System.Drawing.Point(773, 415);
            this.Password_txt.Multiline = true;
            this.Password_txt.Name = "Password_txt";
            this.Password_txt.Size = new System.Drawing.Size(221, 42);
            this.Password_txt.TabIndex = 7;
            // 
            // Email_txt
            // 
            this.Email_txt.Font = new System.Drawing.Font("Cambria", 12F);
            this.Email_txt.Location = new System.Drawing.Point(773, 332);
            this.Email_txt.Multiline = true;
            this.Email_txt.Name = "Email_txt";
            this.Email_txt.Size = new System.Drawing.Size(221, 40);
            this.Email_txt.TabIndex = 8;
            // 
            // Role_txt
            // 
            this.Role_txt.Font = new System.Drawing.Font("Cambria", 12F);
            this.Role_txt.FormattingEnabled = true;
            this.Role_txt.Location = new System.Drawing.Point(773, 261);
            this.Role_txt.Name = "Role_txt";
            this.Role_txt.Size = new System.Drawing.Size(221, 31);
            this.Role_txt.TabIndex = 11;
            this.Role_txt.SelectedIndexChanged += new System.EventHandler(this.Role_txt_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.button1.Font = new System.Drawing.Font("Cambria", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.button1.Location = new System.Drawing.Point(1029, 692);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(268, 66);
            this.button1.TabIndex = 12;
            this.button1.Text = "Sign Up";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.linkLabel1.Location = new System.Drawing.Point(1389, 818);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(410, 34);
            this.linkLabel1.TabIndex = 13;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Already have an account? Login";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // CardNo_text
            // 
            this.CardNo_text.Font = new System.Drawing.Font("Cambria", 12F);
            this.CardNo_text.Location = new System.Drawing.Point(773, 576);
            this.CardNo_text.Multiline = true;
            this.CardNo_text.Name = "CardNo_text";
            this.CardNo_text.Size = new System.Drawing.Size(221, 42);
            this.CardNo_text.TabIndex = 15;
            // 
            // CardNo_label
            // 
            this.CardNo_label.AutoSize = true;
            this.CardNo_label.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CardNo_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.CardNo_label.Location = new System.Drawing.Point(498, 576);
            this.CardNo_label.Name = "CardNo_label";
            this.CardNo_label.Size = new System.Drawing.Size(239, 43);
            this.CardNo_label.TabIndex = 14;
            this.CardNo_label.Text = "Card Number";
            // 
            // Phone_Txt
            // 
            this.Phone_Txt.Font = new System.Drawing.Font("Cambria", 12F);
            this.Phone_Txt.Location = new System.Drawing.Point(773, 495);
            this.Phone_Txt.Multiline = true;
            this.Phone_Txt.Name = "Phone_Txt";
            this.Phone_Txt.Size = new System.Drawing.Size(221, 42);
            this.Phone_Txt.TabIndex = 17;
            // 
            // Phone_Label
            // 
            this.Phone_Label.AutoSize = true;
            this.Phone_Label.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phone_Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Phone_Label.Location = new System.Drawing.Point(498, 495);
            this.Phone_Label.Name = "Phone_Label";
            this.Phone_Label.Size = new System.Drawing.Size(264, 43);
            this.Phone_Label.TabIndex = 16;
            this.Phone_Label.Text = "Phone Number";
            // 
            // SignUpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1838, 894);
            this.Controls.Add(this.Phone_Txt);
            this.Controls.Add(this.Phone_Label);
            this.Controls.Add(this.CardNo_text);
            this.Controls.Add(this.CardNo_label);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Role_txt);
            this.Controls.Add(this.Email_txt);
            this.Controls.Add(this.Password_txt);
            this.Controls.Add(this.Name_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.password);
            this.Controls.Add(this.Email);
            this.Name = "SignUpForm";
            this.Text = "SignUpForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.SignUpForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label password;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Name_txt;
        private System.Windows.Forms.TextBox Password_txt;
        private System.Windows.Forms.TextBox Email_txt;
        private System.Windows.Forms.ComboBox Role_txt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.TextBox CardNo_text;
        private System.Windows.Forms.Label CardNo_label;
        private System.Windows.Forms.TextBox Phone_Txt;
        private System.Windows.Forms.Label Phone_Label;
    }
}