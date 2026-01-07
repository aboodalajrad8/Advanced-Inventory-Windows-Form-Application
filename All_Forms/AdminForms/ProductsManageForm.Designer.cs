namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    partial class ProductsManageForm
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
            this.components = new System.ComponentModel.Container();
            this.DataGridView_Products = new System.Windows.Forms.DataGridView();
            this.TextBox_CategoryName = new System.Windows.Forms.TextBox();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.TextBox_CategoryId = new System.Windows.Forms.TextBox();
            this.TextBox_Name = new System.Windows.Forms.TextBox();
            this.TextBox_Price = new System.Windows.Forms.TextBox();
            this.TextBox_Low = new System.Windows.Forms.TextBox();
            this.TextBox_High = new System.Windows.Forms.TextBox();
            this.TextBox_Quantity = new System.Windows.Forms.TextBox();
            this.TextBox_CompanyName = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Button_SaveProduct = new System.Windows.Forms.Button();
            this.DataGridView_Categories = new System.Windows.Forms.DataGridView();
            this.Button_EditProduct = new System.Windows.Forms.Button();
            this.TextBox_ProductId = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Products)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView_Products
            // 
            this.DataGridView_Products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Products.Location = new System.Drawing.Point(326, 0);
            this.DataGridView_Products.Name = "DataGridView_Products";
            this.DataGridView_Products.ReadOnly = true;
            this.DataGridView_Products.RowHeadersWidth = 51;
            this.DataGridView_Products.RowTemplate.Height = 24;
            this.DataGridView_Products.Size = new System.Drawing.Size(475, 151);
            this.DataGridView_Products.TabIndex = 1;
            this.DataGridView_Products.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Products_CellContentClick);
            this.DataGridView_Products.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Products_CellDoubleClick);
            // 
            // TextBox_CategoryName
            // 
            this.TextBox_CategoryName.Enabled = false;
            this.TextBox_CategoryName.Location = new System.Drawing.Point(0, 282);
            this.TextBox_CategoryName.Name = "TextBox_CategoryName";
            this.TextBox_CategoryName.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CategoryName.TabIndex = 2;
            this.TextBox_CategoryName.TextChanged += new System.EventHandler(this.TextBox_CategoryName_TextChanged);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // TextBox_CategoryId
            // 
            this.TextBox_CategoryId.Enabled = false;
            this.TextBox_CategoryId.Location = new System.Drawing.Point(118, 282);
            this.TextBox_CategoryId.Name = "TextBox_CategoryId";
            this.TextBox_CategoryId.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CategoryId.TabIndex = 3;
            this.TextBox_CategoryId.TextChanged += new System.EventHandler(this.TextBox_CategoryId_TextChanged);
            // 
            // TextBox_Name
            // 
            this.TextBox_Name.Location = new System.Drawing.Point(443, 181);
            this.TextBox_Name.Name = "TextBox_Name";
            this.TextBox_Name.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Name.TabIndex = 4;
            // 
            // TextBox_Price
            // 
            this.TextBox_Price.Location = new System.Drawing.Point(443, 223);
            this.TextBox_Price.Name = "TextBox_Price";
            this.TextBox_Price.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Price.TabIndex = 5;
            // 
            // TextBox_Low
            // 
            this.TextBox_Low.Location = new System.Drawing.Point(443, 261);
            this.TextBox_Low.Name = "TextBox_Low";
            this.TextBox_Low.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Low.TabIndex = 6;
            // 
            // TextBox_High
            // 
            this.TextBox_High.Location = new System.Drawing.Point(443, 308);
            this.TextBox_High.Name = "TextBox_High";
            this.TextBox_High.Size = new System.Drawing.Size(100, 22);
            this.TextBox_High.TabIndex = 7;
            // 
            // TextBox_Quantity
            // 
            this.TextBox_Quantity.Location = new System.Drawing.Point(443, 360);
            this.TextBox_Quantity.Name = "TextBox_Quantity";
            this.TextBox_Quantity.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Quantity.TabIndex = 8;
            // 
            // TextBox_CompanyName
            // 
            this.TextBox_CompanyName.Location = new System.Drawing.Point(443, 403);
            this.TextBox_CompanyName.Name = "TextBox_CompanyName";
            this.TextBox_CompanyName.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CompanyName.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(323, 184);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(323, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Price";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(323, 261);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Low";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(323, 308);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "High";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(323, 360);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "Quantity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(323, 406);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Company";
            // 
            // Button_SaveProduct
            // 
            this.Button_SaveProduct.Location = new System.Drawing.Point(640, 184);
            this.Button_SaveProduct.Name = "Button_SaveProduct";
            this.Button_SaveProduct.Size = new System.Drawing.Size(124, 23);
            this.Button_SaveProduct.TabIndex = 16;
            this.Button_SaveProduct.Text = "Save Product";
            this.Button_SaveProduct.UseVisualStyleBackColor = true;
            this.Button_SaveProduct.Click += new System.EventHandler(this.Button_SaveProduct_Click);
            // 
            // DataGridView_Categories
            // 
            this.DataGridView_Categories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Categories.Location = new System.Drawing.Point(0, 0);
            this.DataGridView_Categories.Name = "DataGridView_Categories";
            this.DataGridView_Categories.ReadOnly = true;
            this.DataGridView_Categories.RowHeadersWidth = 51;
            this.DataGridView_Categories.RowTemplate.Height = 24;
            this.DataGridView_Categories.Size = new System.Drawing.Size(165, 151);
            this.DataGridView_Categories.TabIndex = 17;
            this.DataGridView_Categories.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Categories_CellContentClick);
            this.DataGridView_Categories.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Categories_CellDoubleClick);
            // 
            // Button_EditProduct
            // 
            this.Button_EditProduct.Location = new System.Drawing.Point(640, 282);
            this.Button_EditProduct.Name = "Button_EditProduct";
            this.Button_EditProduct.Size = new System.Drawing.Size(112, 23);
            this.Button_EditProduct.TabIndex = 18;
            this.Button_EditProduct.Text = "Edit Product";
            this.Button_EditProduct.UseVisualStyleBackColor = true;
            this.Button_EditProduct.Click += new System.EventHandler(this.Button_EditProduct_Click);
            // 
            // TextBox_ProductId
            // 
            this.TextBox_ProductId.Location = new System.Drawing.Point(664, 351);
            this.TextBox_ProductId.Name = "TextBox_ProductId";
            this.TextBox_ProductId.ReadOnly = true;
            this.TextBox_ProductId.Size = new System.Drawing.Size(100, 22);
            this.TextBox_ProductId.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(584, 357);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "ProductId";
            // 
            // ProductsManageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.TextBox_ProductId);
            this.Controls.Add(this.Button_EditProduct);
            this.Controls.Add(this.DataGridView_Categories);
            this.Controls.Add(this.Button_SaveProduct);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox_CompanyName);
            this.Controls.Add(this.TextBox_Quantity);
            this.Controls.Add(this.TextBox_High);
            this.Controls.Add(this.TextBox_Low);
            this.Controls.Add(this.TextBox_Price);
            this.Controls.Add(this.TextBox_Name);
            this.Controls.Add(this.TextBox_CategoryId);
            this.Controls.Add(this.TextBox_CategoryName);
            this.Controls.Add(this.DataGridView_Products);
            this.Name = "ProductsManageForm";
            this.Text = "ProductsManageForm";
            this.Load += new System.EventHandler(this.ProductsManageForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Products)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DataGridView_Products;
        private System.Windows.Forms.TextBox TextBox_CategoryName;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.TextBox TextBox_CategoryId;
        private System.Windows.Forms.TextBox TextBox_Name;
        private System.Windows.Forms.TextBox TextBox_Price;
        private System.Windows.Forms.TextBox TextBox_Low;
        private System.Windows.Forms.TextBox TextBox_High;
        private System.Windows.Forms.TextBox TextBox_Quantity;
        private System.Windows.Forms.TextBox TextBox_CompanyName;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button Button_SaveProduct;
        private System.Windows.Forms.DataGridView DataGridView_Categories;
        private System.Windows.Forms.Button Button_EditProduct;
        private System.Windows.Forms.TextBox TextBox_ProductId;
        private System.Windows.Forms.Label label7;
    }
}