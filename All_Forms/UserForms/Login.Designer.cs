using System.IO;

namespace Advanced_InventoryApp
{
    partial class Login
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
         
            this.TextBox_Email = new System.Windows.Forms.TextBox();
            this.TextBox_Password = new System.Windows.Forms.TextBox();
            this.label_Email = new System.Windows.Forms.Label();
            this.Button_Login = new System.Windows.Forms.Button();
            this.Button_SignUp = new System.Windows.Forms.Button();
            this.label_Password = new System.Windows.Forms.Label();
            this.label_DoNotHaveAccount = new System.Windows.Forms.Label();


            this.SuspendLayout();
            // 
            // TextBox_Email
            // 
            this.TextBox_Email.Location = new System.Drawing.Point(121, 99);
            this.TextBox_Email.Name = "TextBox_Email";
            this.TextBox_Email.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Email.TabIndex = 0;
            // 
            // TextBox_Password
            // 
            this.TextBox_Password.Location = new System.Drawing.Point(121, 155);
            this.TextBox_Password.Name = "TextBox_Password";
            this.TextBox_Password.PasswordChar = '*';
            this.TextBox_Password.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Password.TabIndex = 1;
            // 
            // label_Email
            // 
            this.label_Email.AutoSize = true;
            this.label_Email.Location = new System.Drawing.Point(48, 102);
            this.label_Email.Name = "label_Email";
            this.label_Email.Size = new System.Drawing.Size(41, 16);
            this.label_Email.TabIndex = 2;
            this.label_Email.Text = "Email";
            // 
            // Button_Login
            // 
            this.Button_Login.Location = new System.Drawing.Point(121, 239);
            this.Button_Login.Name = "Button_Login";
            this.Button_Login.Size = new System.Drawing.Size(75, 23);
            this.Button_Login.TabIndex = 3;
            this.Button_Login.Text = "Login";
            this.Button_Login.UseVisualStyleBackColor = true;
            this.Button_Login.Click += new System.EventHandler(this.Button_Login_Click);
            // 
            // Button_SignUp
            // 
            this.Button_SignUp.Location = new System.Drawing.Point(492, 239);
            this.Button_SignUp.Name = "Button_SignUp";
            this.Button_SignUp.Size = new System.Drawing.Size(75, 23);
            this.Button_SignUp.TabIndex = 4;
            this.Button_SignUp.Text = "Sign Up";
            this.Button_SignUp.UseVisualStyleBackColor = true;
            this.Button_SignUp.Click += new System.EventHandler(this.Button_SignUp_Click);
            // 
            // label_Password
            // 
            this.label_Password.AutoSize = true;
            this.label_Password.Location = new System.Drawing.Point(48, 155);
            this.label_Password.Name = "label_Password";
            this.label_Password.Size = new System.Drawing.Size(67, 16);
            this.label_Password.TabIndex = 5;
            this.label_Password.Text = "Password";
            // 
            // label_DoNotHaveAccount
            // 
            this.label_DoNotHaveAccount.AutoSize = true;
            this.label_DoNotHaveAccount.Location = new System.Drawing.Point(489, 172);
            this.label_DoNotHaveAccount.Name = "label_DoNotHaveAccount";
            this.label_DoNotHaveAccount.Size = new System.Drawing.Size(134, 16);
            this.label_DoNotHaveAccount.TabIndex = 6;
            this.label_DoNotHaveAccount.Text = "Don\'t have account ? ";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label_DoNotHaveAccount);
            this.Controls.Add(this.label_Password);
            this.Controls.Add(this.Button_SignUp);
            this.Controls.Add(this.Button_Login);
            this.Controls.Add(this.label_Email);
            this.Controls.Add(this.TextBox_Password);
            this.Controls.Add(this.TextBox_Email);
            this.Name = "Login";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_Email;
        private System.Windows.Forms.TextBox TextBox_Password;
        private System.Windows.Forms.Label label_Email;
        private System.Windows.Forms.Button Button_Login;
        private System.Windows.Forms.Button Button_SignUp;
        private System.Windows.Forms.Label label_Password;
        private System.Windows.Forms.Label label_DoNotHaveAccount;
    }
}

