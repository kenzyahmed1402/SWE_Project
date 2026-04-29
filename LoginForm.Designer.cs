namespace SWE_Project
{
    partial class LoginForm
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
            this.Password = new System.Windows.Forms.Label();
            this.Pass_Txt = new System.Windows.Forms.TextBox();
            this.Login = new System.Windows.Forms.Button();
            this.Phone_Txt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Email.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Email.Location = new System.Drawing.Point(509, 329);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(273, 44);
            this.Email.TabIndex = 1;
            this.Email.Text = "Phone Number";
            // 
            // Password
            // 
            this.Password.AutoSize = true;
            this.Password.Font = new System.Drawing.Font("Cambria", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Password.Location = new System.Drawing.Point(509, 384);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(187, 44);
            this.Password.TabIndex = 2;
            this.Password.Text = "Password";
            // 
            // Pass_Txt
            // 
            this.Pass_Txt.Font = new System.Drawing.Font("Cambria", 12F);
            this.Pass_Txt.Location = new System.Drawing.Point(807, 387);
            this.Pass_Txt.Multiline = true;
            this.Pass_Txt.Name = "Pass_Txt";
            this.Pass_Txt.Size = new System.Drawing.Size(221, 40);
            this.Pass_Txt.TabIndex = 4;
            this.Pass_Txt.TextChanged += new System.EventHandler(this.Pass_Txt_TextChanged);
            // 
            // Login
            // 
            this.Login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Login.Font = new System.Drawing.Font("Cambria", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.Login.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Login.Location = new System.Drawing.Point(941, 523);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(268, 66);
            this.Login.TabIndex = 5;
            this.Login.Text = "Login";
            this.Login.UseVisualStyleBackColor = false;
            this.Login.Click += new System.EventHandler(this.Login_Click);
            // 
            // Phone_Txt
            // 
            this.Phone_Txt.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phone_Txt.Location = new System.Drawing.Point(807, 329);
            this.Phone_Txt.Multiline = true;
            this.Phone_Txt.Name = "Phone_Txt";
            this.Phone_Txt.Size = new System.Drawing.Size(221, 40);
            this.Phone_Txt.TabIndex = 3;
            this.Phone_Txt.TextChanged += new System.EventHandler(this.Email_Txt_TextChanged);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1834, 802);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.Pass_Txt);
            this.Controls.Add(this.Phone_Txt);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Email);
            this.Name = "LoginForm";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.TextBox Pass_Txt;
        private System.Windows.Forms.Button Login;
        private System.Windows.Forms.TextBox Phone_Txt;
    }
}

