namespace Advanced_InventoryApp
{
    partial class AdminForm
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
            this.TextBox_UserName = new System.Windows.Forms.TextBox();
            this.TextBox_Email = new System.Windows.Forms.TextBox();
            this.TextBox_Password = new System.Windows.Forms.TextBox();
            this.Button_AddEmployee = new System.Windows.Forms.Button();
            this.Label_info = new System.Windows.Forms.Label();
            this.Button_DeleteEmployeeFormLoad = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Button_Manage_Categories = new System.Windows.Forms.Button();
            this.Button_SalesReports = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TextBox_UserName
            // 
            this.TextBox_UserName.Location = new System.Drawing.Point(40, 48);
            this.TextBox_UserName.Name = "TextBox_UserName";
            this.TextBox_UserName.Size = new System.Drawing.Size(100, 22);
            this.TextBox_UserName.TabIndex = 0;
            // 
            // TextBox_Email
            // 
            this.TextBox_Email.Location = new System.Drawing.Point(40, 112);
            this.TextBox_Email.Name = "TextBox_Email";
            this.TextBox_Email.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Email.TabIndex = 1;
            // 
            // TextBox_Password
            // 
            this.TextBox_Password.Location = new System.Drawing.Point(40, 176);
            this.TextBox_Password.Name = "TextBox_Password";
            this.TextBox_Password.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Password.TabIndex = 2;
            // 
            // Button_AddEmployee
            // 
            this.Button_AddEmployee.Location = new System.Drawing.Point(40, 245);
            this.Button_AddEmployee.Name = "Button_AddEmployee";
            this.Button_AddEmployee.Size = new System.Drawing.Size(126, 39);
            this.Button_AddEmployee.TabIndex = 3;
            this.Button_AddEmployee.Text = "Add Employee";
            this.Button_AddEmployee.UseVisualStyleBackColor = true;
            this.Button_AddEmployee.Click += new System.EventHandler(this.Button_AddEmployee_Click);
            // 
            // Label_info
            // 
            this.Label_info.Location = new System.Drawing.Point(432, 146);
            this.Label_info.Name = "Label_info";
            this.Label_info.Size = new System.Drawing.Size(356, 85);
            this.Label_info.TabIndex = 4;
            this.Label_info.Text = "info";
            // 
            // Button_DeleteEmployeeFormLoad
            // 
            this.Button_DeleteEmployeeFormLoad.Location = new System.Drawing.Point(185, 245);
            this.Button_DeleteEmployeeFormLoad.Name = "Button_DeleteEmployeeFormLoad";
            this.Button_DeleteEmployeeFormLoad.Size = new System.Drawing.Size(126, 39);
            this.Button_DeleteEmployeeFormLoad.TabIndex = 5;
            this.Button_DeleteEmployeeFormLoad.Text = "Delete Employee";
            this.Button_DeleteEmployeeFormLoad.UseVisualStyleBackColor = true;
            this.Button_DeleteEmployeeFormLoad.Click += new System.EventHandler(this.Button_DeleteEmployeeFormLoad_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(160, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Employee UserName";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Employee Email";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(151, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Employee Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(432, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Info : ";
            // 
            // Button_Manage_Categories
            // 
            this.Button_Manage_Categories.Location = new System.Drawing.Point(630, 330);
            this.Button_Manage_Categories.Name = "Button_Manage_Categories";
            this.Button_Manage_Categories.Size = new System.Drawing.Size(137, 29);
            this.Button_Manage_Categories.TabIndex = 10;
            this.Button_Manage_Categories.Text = "Categories Manage ! ";
            this.Button_Manage_Categories.UseVisualStyleBackColor = true;
            this.Button_Manage_Categories.Click += new System.EventHandler(this.Button_Manage_Categories_Click);
            // 
            // Button_SalesReports
            // 
            this.Button_SalesReports.Location = new System.Drawing.Point(96, 353);
            this.Button_SalesReports.Name = "Button_SalesReports";
            this.Button_SalesReports.Size = new System.Drawing.Size(137, 29);
            this.Button_SalesReports.TabIndex = 11;
            this.Button_SalesReports.Text = "All Sales Report";
            this.Button_SalesReports.UseVisualStyleBackColor = true;
            this.Button_SalesReports.Click += new System.EventHandler(this.Button_SalesReports_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_SalesReports);
            this.Controls.Add(this.Button_Manage_Categories);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Button_DeleteEmployeeFormLoad);
            this.Controls.Add(this.Label_info);
            this.Controls.Add(this.Button_AddEmployee);
            this.Controls.Add(this.TextBox_Password);
            this.Controls.Add(this.TextBox_Email);
            this.Controls.Add(this.TextBox_UserName);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBox_UserName;
        private System.Windows.Forms.TextBox TextBox_Email;
        private System.Windows.Forms.TextBox TextBox_Password;
        private System.Windows.Forms.Button Button_AddEmployee;
        private System.Windows.Forms.Label Label_info;
        private System.Windows.Forms.Button Button_DeleteEmployeeFormLoad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Button_Manage_Categories;
        private System.Windows.Forms.Button Button_SalesReports;
    }
}