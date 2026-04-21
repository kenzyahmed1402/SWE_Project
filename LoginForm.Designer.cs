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
            this.Email_Txt = new System.Windows.Forms.TextBox();
            this.Pass_Txt = new System.Windows.Forms.TextBox();
            this.Login = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Location = new System.Drawing.Point(80, 70);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(39, 17);
            this.Email.TabIndex = 1;
            this.Email.Text = "Email";
            // 
            // Password
            // 
            this.Password.AutoSize = true;
            this.Password.Location = new System.Drawing.Point(80, 123);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(66, 17);
            this.Password.TabIndex = 2;
            this.Password.Text = "Password";
            // 
            // Email_Txt
            // 
            this.Email_Txt.Location = new System.Drawing.Point(202, 70);
            this.Email_Txt.Name = "Email_Txt";
            this.Email_Txt.Size = new System.Drawing.Size(100, 24);
            this.Email_Txt.TabIndex = 3;
            this.Email_Txt.TextChanged += new System.EventHandler(this.Email_Txt_TextChanged);
            // 
            // Pass_Txt
            // 
            this.Pass_Txt.Location = new System.Drawing.Point(202, 116);
            this.Pass_Txt.Name = "Pass_Txt";
            this.Pass_Txt.Size = new System.Drawing.Size(100, 24);
            this.Pass_Txt.TabIndex = 4;
            this.Pass_Txt.TextChanged += new System.EventHandler(this.Pass_Txt_TextChanged);
            // 
            // Login
            // 
            this.Login.Location = new System.Drawing.Point(226, 224);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(151, 37);
            this.Login.TabIndex = 5;
            this.Login.Text = "Login";
            this.Login.UseVisualStyleBackColor = true;
            this.Login.Click += new System.EventHandler(this.Login_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.Pass_Txt);
            this.Controls.Add(this.Email_Txt);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Email);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.TextBox Email_Txt;
        private System.Windows.Forms.TextBox Pass_Txt;
        private System.Windows.Forms.Button Login;
    }
}

