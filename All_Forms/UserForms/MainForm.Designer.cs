namespace Advanced_InventoryApp
{
    partial class MainForm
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
            this.Label_Welcome = new System.Windows.Forms.Label();
            this.Label_Email = new System.Windows.Forms.Label();
            this.Label_Balance = new System.Windows.Forms.Label();
            this.Button_Buy = new System.Windows.Forms.Button();
            this.Button_LogOut = new System.Windows.Forms.Button();
            this.Button_ChangeLanuage = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label_Welcome
            // 
            this.Label_Welcome.AutoSize = true;
            this.Label_Welcome.BackColor = System.Drawing.SystemColors.Control;
            this.Label_Welcome.Location = new System.Drawing.Point(318, 36);
            this.Label_Welcome.Name = "Label_Welcome";
            this.Label_Welcome.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label_Welcome.Size = new System.Drawing.Size(101, 48);
            this.Label_Welcome.TabIndex = 0;
            this.Label_Welcome.Text = "Welcome - user\r\n\r\n\r\n";
            this.Label_Welcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label_Email
            // 
            this.Label_Email.AutoSize = true;
            this.Label_Email.Location = new System.Drawing.Point(318, 100);
            this.Label_Email.Name = "Label_Email";
            this.Label_Email.Size = new System.Drawing.Size(84, 16);
            this.Label_Email.TabIndex = 1;
            this.Label_Email.Text = "Email - email";
            this.Label_Email.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label_Balance
            // 
            this.Label_Balance.AutoSize = true;
            this.Label_Balance.Location = new System.Drawing.Point(318, 142);
            this.Label_Balance.Name = "Label_Balance";
            this.Label_Balance.Size = new System.Drawing.Size(87, 16);
            this.Label_Balance.TabIndex = 2;
            this.Label_Balance.Text = "Balance = 0.0";
            this.Label_Balance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Button_Buy
            // 
            this.Button_Buy.Location = new System.Drawing.Point(90, 220);
            this.Button_Buy.Name = "Button_Buy";
            this.Button_Buy.Size = new System.Drawing.Size(123, 48);
            this.Button_Buy.TabIndex = 3;
            this.Button_Buy.Text = "Find Aproduct";
            this.Button_Buy.UseVisualStyleBackColor = true;
            this.Button_Buy.Click += new System.EventHandler(this.Button_Buy_Click);
            // 
            // Button_LogOut
            // 
            this.Button_LogOut.Location = new System.Drawing.Point(700, 374);
            this.Button_LogOut.Name = "Button_LogOut";
            this.Button_LogOut.Size = new System.Drawing.Size(75, 40);
            this.Button_LogOut.TabIndex = 4;
            this.Button_LogOut.Text = "Logout";
            this.Button_LogOut.UseVisualStyleBackColor = true;
            this.Button_LogOut.Click += new System.EventHandler(this.Button_LogOut_Click);
            // 
            // Button_ChangeLanuage
            // 
            this.Button_ChangeLanuage.Location = new System.Drawing.Point(691, 36);
            this.Button_ChangeLanuage.Name = "Button_ChangeLanuage";
            this.Button_ChangeLanuage.Size = new System.Drawing.Size(75, 28);
            this.Button_ChangeLanuage.TabIndex = 5;
            this.Button_ChangeLanuage.Text = "ar | en";
            this.Button_ChangeLanuage.UseVisualStyleBackColor = true;
            this.Button_ChangeLanuage.Click += new System.EventHandler(this.Button_ChangeLanuage_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_ChangeLanuage);
            this.Controls.Add(this.Button_LogOut);
            this.Controls.Add(this.Button_Buy);
            this.Controls.Add(this.Label_Balance);
            this.Controls.Add(this.Label_Email);
            this.Controls.Add(this.Label_Welcome);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_Welcome;
        private System.Windows.Forms.Label Label_Email;
        private System.Windows.Forms.Label Label_Balance;
        private System.Windows.Forms.Button Button_Buy;
        private System.Windows.Forms.Button Button_LogOut;
        private System.Windows.Forms.Button Button_ChangeLanuage;
    }
}