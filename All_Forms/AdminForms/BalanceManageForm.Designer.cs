namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    partial class BalanceManageForm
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
            this.TextBox_UserEmail = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TextBox_AddBalance = new System.Windows.Forms.TextBox();
            this.Button_SearchUser = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.TextBox_Id = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBox_Balance = new System.Windows.Forms.TextBox();
            this.Button_AddBalance = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextBox_UserEmail
            // 
            this.TextBox_UserEmail.Location = new System.Drawing.Point(117, 27);
            this.TextBox_UserEmail.Name = "TextBox_UserEmail";
            this.TextBox_UserEmail.Size = new System.Drawing.Size(100, 22);
            this.TextBox_UserEmail.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "User Email";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(399, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Enter Balance to add ";
            // 
            // TextBox_AddBalance
            // 
            this.TextBox_AddBalance.Location = new System.Drawing.Point(566, 65);
            this.TextBox_AddBalance.Name = "TextBox_AddBalance";
            this.TextBox_AddBalance.Size = new System.Drawing.Size(100, 22);
            this.TextBox_AddBalance.TabIndex = 2;
            // 
            // Button_SearchUser
            // 
            this.Button_SearchUser.Location = new System.Drawing.Point(21, 89);
            this.Button_SearchUser.Name = "Button_SearchUser";
            this.Button_SearchUser.Size = new System.Drawing.Size(109, 23);
            this.Button_SearchUser.TabIndex = 4;
            this.Button_SearchUser.Text = "Search User";
            this.Button_SearchUser.UseVisualStyleBackColor = true;
            this.Button_SearchUser.Click += new System.EventHandler(this.Button_SearchUser_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "User Id";
            // 
            // TextBox_Id
            // 
            this.TextBox_Id.Location = new System.Drawing.Point(117, 182);
            this.TextBox_Id.Name = "TextBox_Id";
            this.TextBox_Id.ReadOnly = true;
            this.TextBox_Id.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Id.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 241);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "User Balance";
            // 
            // TextBox_Balance
            // 
            this.TextBox_Balance.Location = new System.Drawing.Point(117, 238);
            this.TextBox_Balance.Name = "TextBox_Balance";
            this.TextBox_Balance.ReadOnly = true;
            this.TextBox_Balance.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Balance.TabIndex = 7;
            // 
            // Button_AddBalance
            // 
            this.Button_AddBalance.Location = new System.Drawing.Point(600, 145);
            this.Button_AddBalance.Name = "Button_AddBalance";
            this.Button_AddBalance.Size = new System.Drawing.Size(77, 23);
            this.Button_AddBalance.TabIndex = 9;
            this.Button_AddBalance.Text = "Add";
            this.Button_AddBalance.UseVisualStyleBackColor = true;
            this.Button_AddBalance.Click += new System.EventHandler(this.Button_AddBalance_Click);
            // 
            // BalanceManageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_AddBalance);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextBox_Balance);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextBox_Id);
            this.Controls.Add(this.Button_SearchUser);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TextBox_AddBalance);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox_UserEmail);
            this.Name = "BalanceManageForm";
            this.Text = "BalanceManageForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_UserEmail;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TextBox_AddBalance;
        private System.Windows.Forms.Button Button_SearchUser;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TextBox_Id;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBox_Balance;
        private System.Windows.Forms.Button Button_AddBalance;
    }
}