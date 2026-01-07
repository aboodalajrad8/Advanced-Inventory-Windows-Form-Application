namespace Advanced_InventoryApp
{
    partial class Reports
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
            this.ComboBox_Reports = new System.Windows.Forms.ComboBox();
            this.Button_ShowReports = new System.Windows.Forms.Button();
            this.DataGridView_TableReports = new System.Windows.Forms.DataGridView();
            this.Label_TotalProductsCount = new System.Windows.Forms.Label();
            this.Button_Save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_TableReports)).BeginInit();
            this.SuspendLayout();
            // 
            // ComboBox_Reports
            // 
            this.ComboBox_Reports.FormattingEnabled = true;
            this.ComboBox_Reports.Location = new System.Drawing.Point(0, 0);
            this.ComboBox_Reports.Name = "ComboBox_Reports";
            this.ComboBox_Reports.Size = new System.Drawing.Size(121, 24);
            this.ComboBox_Reports.TabIndex = 0;
            this.ComboBox_Reports.SelectedIndexChanged += new System.EventHandler(this.ComboBox_Reports_SelectedIndexChanged);
            // 
            // Button_ShowReports
            // 
            this.Button_ShowReports.Location = new System.Drawing.Point(25, 115);
            this.Button_ShowReports.Name = "Button_ShowReports";
            this.Button_ShowReports.Size = new System.Drawing.Size(145, 61);
            this.Button_ShowReports.TabIndex = 1;
            this.Button_ShowReports.Text = "Show Reports";
            this.Button_ShowReports.UseVisualStyleBackColor = true;
            this.Button_ShowReports.Click += new System.EventHandler(this.Button_ShowReports_Click);
            // 
            // DataGridView_TableReports
            // 
            this.DataGridView_TableReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_TableReports.Location = new System.Drawing.Point(247, 149);
            this.DataGridView_TableReports.Name = "DataGridView_TableReports";
            this.DataGridView_TableReports.RowHeadersWidth = 51;
            this.DataGridView_TableReports.RowTemplate.Height = 24;
            this.DataGridView_TableReports.Size = new System.Drawing.Size(240, 150);
            this.DataGridView_TableReports.TabIndex = 2;
            this.DataGridView_TableReports.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_TableReports_CellContentClick);
            // 
            // Label_TotalProductsCount
            // 
            this.Label_TotalProductsCount.AutoSize = true;
            this.Label_TotalProductsCount.Location = new System.Drawing.Point(323, 72);
            this.Label_TotalProductsCount.Name = "Label_TotalProductsCount";
            this.Label_TotalProductsCount.Size = new System.Drawing.Size(87, 16);
            this.Label_TotalProductsCount.TabIndex = 3;
            this.Label_TotalProductsCount.Text = "total products";
            // 
            // Button_Save
            // 
            this.Button_Save.Location = new System.Drawing.Point(559, 309);
            this.Button_Save.Name = "Button_Save";
            this.Button_Save.Size = new System.Drawing.Size(75, 23);
            this.Button_Save.TabIndex = 4;
            this.Button_Save.Text = "Save";
            this.Button_Save.UseVisualStyleBackColor = true;
            this.Button_Save.Click += new System.EventHandler(this.Button_Save_Click);
            // 
            // Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_Save);
            this.Controls.Add(this.Label_TotalProductsCount);
            this.Controls.Add(this.DataGridView_TableReports);
            this.Controls.Add(this.Button_ShowReports);
            this.Controls.Add(this.ComboBox_Reports);
            this.Name = "Reports";
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.Reports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_TableReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ComboBox_Reports;
        private System.Windows.Forms.Button Button_ShowReports;
        private System.Windows.Forms.DataGridView DataGridView_TableReports;
        private System.Windows.Forms.Label Label_TotalProductsCount;
        private System.Windows.Forms.Button Button_Save;
    }
}