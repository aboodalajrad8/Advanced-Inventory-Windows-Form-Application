namespace Advanced_InventoryApp
{
    partial class RegisterFrom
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
            this.TextBox_Name = new System.Windows.Forms.TextBox();
            this.TextBox_Password = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBox_Email = new System.Windows.Forms.TextBox();
            this.TextBox_CondirmPassword = new System.Windows.Forms.TextBox();
            this.Button_Register = new System.Windows.Forms.Button();
            this.Label_Already_Have_Account = new System.Windows.Forms.Label();
            this.Button_Login = new System.Windows.Forms.Button();
            this.Button_ShowPassword = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextBox_Name
            // 
            this.TextBox_Name.Location = new System.Drawing.Point(273, 104);
            this.TextBox_Name.Name = "TextBox_Name";
            this.TextBox_Name.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Name.TabIndex = 0;
            // 
            // TextBox_Password
            // 
            this.TextBox_Password.Location = new System.Drawing.Point(273, 205);
            this.TextBox_Password.Name = "TextBox_Password";
            this.TextBox_Password.PasswordChar = '*';
            this.TextBox_Password.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Password.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(129, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Full Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(129, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Email Address";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(129, 211);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(129, 262);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Confirm Password";
            // 
            // TextBox_Email
            // 
            this.TextBox_Email.Location = new System.Drawing.Point(273, 154);
            this.TextBox_Email.Name = "TextBox_Email";
            this.TextBox_Email.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Email.TabIndex = 6;
            // 
            // TextBox_CondirmPassword
            // 
            this.TextBox_CondirmPassword.Location = new System.Drawing.Point(273, 259);
            this.TextBox_CondirmPassword.Name = "TextBox_CondirmPassword";
            this.TextBox_CondirmPassword.PasswordChar = '*';
            this.TextBox_CondirmPassword.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CondirmPassword.TabIndex = 7;
            // 
            // Button_Register
            // 
            this.Button_Register.Location = new System.Drawing.Point(316, 342);
            this.Button_Register.Name = "Button_Register";
            this.Button_Register.Size = new System.Drawing.Size(79, 37);
            this.Button_Register.TabIndex = 8;
            this.Button_Register.Text = "Register";
            this.Button_Register.UseVisualStyleBackColor = true;
            this.Button_Register.Click += new System.EventHandler(this.Button_Register_Click);
            // 
            // Label_Already_Have_Account
            // 
            this.Label_Already_Have_Account.AutoSize = true;
            this.Label_Already_Have_Account.Location = new System.Drawing.Point(484, 311);
            this.Label_Already_Have_Account.Name = "Label_Already_Have_Account";
            this.Label_Already_Have_Account.Size = new System.Drawing.Size(162, 16);
            this.Label_Already_Have_Account.TabIndex = 9;
            this.Label_Already_Have_Account.Text = "Already Has An Account ?";
            // 
            // Button_Login
            // 
            this.Button_Login.Location = new System.Drawing.Point(518, 342);
            this.Button_Login.Name = "Button_Login";
            this.Button_Login.Size = new System.Drawing.Size(84, 37);
            this.Button_Login.TabIndex = 10;
            this.Button_Login.Text = "Login";
            this.Button_Login.UseVisualStyleBackColor = true;
            this.Button_Login.Click += new System.EventHandler(this.Button_Login_Click);
            // 
            // Button_ShowPassword
            // 
            this.Button_ShowPassword.Location = new System.Drawing.Point(406, 228);
            this.Button_ShowPassword.Name = "Button_ShowPassword";
            this.Button_ShowPassword.Size = new System.Drawing.Size(133, 36);
            this.Button_ShowPassword.TabIndex = 11;
            this.Button_ShowPassword.Text = "Show Password";
            this.Button_ShowPassword.UseVisualStyleBackColor = true;
            this.Button_ShowPassword.Click += new System.EventHandler(this.Button_ShowPassword_Click);
            // 
            // RegisterFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_ShowPassword);
            this.Controls.Add(this.Button_Login);
            this.Controls.Add(this.Label_Already_Have_Account);
            this.Controls.Add(this.Button_Register);
            this.Controls.Add(this.TextBox_CondirmPassword);
            this.Controls.Add(this.TextBox_Email);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox_Password);
            this.Controls.Add(this.TextBox_Name);
            this.Name = "RegisterFrom";
            this.Text = "RegisterFrom";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_Name;
        private System.Windows.Forms.TextBox TextBox_Password;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBox_Email;
        private System.Windows.Forms.TextBox TextBox_CondirmPassword;
        private System.Windows.Forms.Button Button_Register;
        private System.Windows.Forms.Label Label_Already_Have_Account;
        private System.Windows.Forms.Button Button_Login;
        private System.Windows.Forms.Button Button_ShowPassword;
    }
}