namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    partial class ReportForm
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
            this.RichTextBox_AllReport = new System.Windows.Forms.RichTextBox();
            this.Button_BackHome = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // RichTextBox_AllReport
            // 
            this.RichTextBox_AllReport.Location = new System.Drawing.Point(34, 26);
            this.RichTextBox_AllReport.Name = "RichTextBox_AllReport";
            this.RichTextBox_AllReport.Size = new System.Drawing.Size(727, 271);
            this.RichTextBox_AllReport.TabIndex = 0;
            this.RichTextBox_AllReport.Text = "";
            // 
            // Button_BackHome
            // 
            this.Button_BackHome.Location = new System.Drawing.Point(12, 415);
            this.Button_BackHome.Name = "Button_BackHome";
            this.Button_BackHome.Size = new System.Drawing.Size(75, 23);
            this.Button_BackHome.TabIndex = 1;
            this.Button_BackHome.Text = "Go Back";
            this.Button_BackHome.UseVisualStyleBackColor = true;
            this.Button_BackHome.Click += new System.EventHandler(this.Button_BackHome_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_BackHome);
            this.Controls.Add(this.RichTextBox_AllReport);
            this.Name = "ReportForm";
            this.Text = "ReportForm";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox RichTextBox_AllReport;
        private System.Windows.Forms.Button Button_BackHome;
    }
}