namespace Advanced_InventoryApp.All_Forms.UserForms
{
    partial class BuyForm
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
            this.DataGridView_Categories = new System.Windows.Forms.DataGridView();
            this.DataGridView_Products = new System.Windows.Forms.DataGridView();
            this.TextBox_CategoryId = new System.Windows.Forms.TextBox();
            this.TextBox_CategoryName = new System.Windows.Forms.TextBox();
            this.TextBox_ProductId = new System.Windows.Forms.TextBox();
            this.TextBox_ProductName = new System.Windows.Forms.TextBox();
            this.TextBox_Quantity = new System.Windows.Forms.TextBox();
            this.TextBox_Price = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Button_AddToCart = new System.Windows.Forms.Button();
            this.DataGridView_CartProducts = new System.Windows.Forms.DataGridView();
            this.TextBox_AvaliableQuantitty = new System.Windows.Forms.TextBox();
            this.TextBox_Low = new System.Windows.Forms.TextBox();
            this.TextBox_High = new System.Windows.Forms.TextBox();
            this.Button_CheckOut = new System.Windows.Forms.Button();
            this.TextBox_Home = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Products)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_CartProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView_Categories
            // 
            this.DataGridView_Categories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Categories.Location = new System.Drawing.Point(1, 43);
            this.DataGridView_Categories.Name = "DataGridView_Categories";
            this.DataGridView_Categories.ReadOnly = true;
            this.DataGridView_Categories.RowHeadersWidth = 51;
            this.DataGridView_Categories.RowTemplate.Height = 24;
            this.DataGridView_Categories.Size = new System.Drawing.Size(165, 151);
            this.DataGridView_Categories.TabIndex = 19;
            this.DataGridView_Categories.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Categories_CellDoubleClick);
            // 
            // DataGridView_Products
            // 
            this.DataGridView_Products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Products.Location = new System.Drawing.Point(251, 43);
            this.DataGridView_Products.Name = "DataGridView_Products";
            this.DataGridView_Products.ReadOnly = true;
            this.DataGridView_Products.RowHeadersWidth = 51;
            this.DataGridView_Products.RowTemplate.Height = 24;
            this.DataGridView_Products.Size = new System.Drawing.Size(475, 151);
            this.DataGridView_Products.TabIndex = 18;
            this.DataGridView_Products.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Products_CellDoubleClick);
            // 
            // TextBox_CategoryId
            // 
            this.TextBox_CategoryId.Enabled = false;
            this.TextBox_CategoryId.Location = new System.Drawing.Point(1, 316);
            this.TextBox_CategoryId.Name = "TextBox_CategoryId";
            this.TextBox_CategoryId.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CategoryId.TabIndex = 21;
            this.TextBox_CategoryId.Visible = false;
            // 
            // TextBox_CategoryName
            // 
            this.TextBox_CategoryName.Enabled = false;
            this.TextBox_CategoryName.Location = new System.Drawing.Point(1, 275);
            this.TextBox_CategoryName.Name = "TextBox_CategoryName";
            this.TextBox_CategoryName.Size = new System.Drawing.Size(100, 22);
            this.TextBox_CategoryName.TabIndex = 20;
            this.TextBox_CategoryName.Visible = false;
            // 
            // TextBox_ProductId
            // 
            this.TextBox_ProductId.Location = new System.Drawing.Point(1, 228);
            this.TextBox_ProductId.Name = "TextBox_ProductId";
            this.TextBox_ProductId.Size = new System.Drawing.Size(100, 22);
            this.TextBox_ProductId.TabIndex = 22;
            this.TextBox_ProductId.Visible = false;
            // 
            // TextBox_ProductName
            // 
            this.TextBox_ProductName.Location = new System.Drawing.Point(385, 228);
            this.TextBox_ProductName.Name = "TextBox_ProductName";
            this.TextBox_ProductName.ReadOnly = true;
            this.TextBox_ProductName.Size = new System.Drawing.Size(152, 22);
            this.TextBox_ProductName.TabIndex = 23;
            // 
            // TextBox_Quantity
            // 
            this.TextBox_Quantity.Location = new System.Drawing.Point(702, 342);
            this.TextBox_Quantity.Name = "TextBox_Quantity";
            this.TextBox_Quantity.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Quantity.TabIndex = 24;
            // 
            // TextBox_Price
            // 
            this.TextBox_Price.Location = new System.Drawing.Point(385, 276);
            this.TextBox_Price.Name = "TextBox_Price";
            this.TextBox_Price.ReadOnly = true;
            this.TextBox_Price.Size = new System.Drawing.Size(152, 22);
            this.TextBox_Price.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(249, 231);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 16);
            this.label1.TabIndex = 26;
            this.label1.Text = "Product Name  :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(596, 342);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 27;
            this.label2.Text = "Enter Quantity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(248, 279);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 16);
            this.label3.TabIndex = 28;
            this.label3.Text = "Price Per Item : ";
            // 
            // Button_AddToCart
            // 
            this.Button_AddToCart.Location = new System.Drawing.Point(702, 370);
            this.Button_AddToCart.Name = "Button_AddToCart";
            this.Button_AddToCart.Size = new System.Drawing.Size(111, 23);
            this.Button_AddToCart.TabIndex = 29;
            this.Button_AddToCart.Text = "Add To Cart ";
            this.Button_AddToCart.UseVisualStyleBackColor = true;
            this.Button_AddToCart.Click += new System.EventHandler(this.Button_AddToCart_Click);
            // 
            // DataGridView_CartProducts
            // 
            this.DataGridView_CartProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_CartProducts.Location = new System.Drawing.Point(922, 40);
            this.DataGridView_CartProducts.Name = "DataGridView_CartProducts";
            this.DataGridView_CartProducts.ReadOnly = true;
            this.DataGridView_CartProducts.RowHeadersWidth = 51;
            this.DataGridView_CartProducts.RowTemplate.Height = 24;
            this.DataGridView_CartProducts.Size = new System.Drawing.Size(298, 167);
            this.DataGridView_CartProducts.TabIndex = 31;
            // 
            // TextBox_AvaliableQuantitty
            // 
            this.TextBox_AvaliableQuantitty.Location = new System.Drawing.Point(385, 335);
            this.TextBox_AvaliableQuantitty.Name = "TextBox_AvaliableQuantitty";
            this.TextBox_AvaliableQuantitty.ReadOnly = true;
            this.TextBox_AvaliableQuantitty.Size = new System.Drawing.Size(100, 22);
            this.TextBox_AvaliableQuantitty.TabIndex = 32;
            // 
            // TextBox_Low
            // 
            this.TextBox_Low.Location = new System.Drawing.Point(385, 386);
            this.TextBox_Low.Name = "TextBox_Low";
            this.TextBox_Low.ReadOnly = true;
            this.TextBox_Low.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Low.TabIndex = 33;
            // 
            // TextBox_High
            // 
            this.TextBox_High.Location = new System.Drawing.Point(385, 419);
            this.TextBox_High.Name = "TextBox_High";
            this.TextBox_High.ReadOnly = true;
            this.TextBox_High.Size = new System.Drawing.Size(100, 22);
            this.TextBox_High.TabIndex = 34;
            // 
            // Button_CheckOut
            // 
            this.Button_CheckOut.Location = new System.Drawing.Point(1074, 363);
            this.Button_CheckOut.Name = "Button_CheckOut";
            this.Button_CheckOut.Size = new System.Drawing.Size(99, 30);
            this.Button_CheckOut.TabIndex = 35;
            this.Button_CheckOut.Text = "CkeckOut";
            this.Button_CheckOut.UseVisualStyleBackColor = true;
            this.Button_CheckOut.Click += new System.EventHandler(this.Button_CheckOut_Click);
            // 
            // TextBox_Home
            // 
            this.TextBox_Home.Location = new System.Drawing.Point(12, 415);
            this.TextBox_Home.Name = "TextBox_Home";
            this.TextBox_Home.Size = new System.Drawing.Size(97, 23);
            this.TextBox_Home.TabIndex = 36;
            this.TextBox_Home.Text = "Back Home";
            this.TextBox_Home.UseVisualStyleBackColor = true;
            this.TextBox_Home.Click += new System.EventHandler(this.TextBox_Home_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(249, 341);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 16);
            this.label4.TabIndex = 37;
            this.label4.Text = "Avaliable Quantity";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(248, 392);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(31, 16);
            this.label6.TabIndex = 39;
            this.label6.Text = "Low";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(249, 425);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 16);
            this.label7.TabIndex = 40;
            this.label7.Text = "High";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 16);
            this.label8.TabIndex = 41;
            this.label8.Text = "Select Category";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(248, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 16);
            this.label9.TabIndex = 42;
            this.label9.Text = "Select Product";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(919, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 16);
            this.label5.TabIndex = 43;
            this.label5.Text = "Your Cart";
            // 
            // BuyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TextBox_Home);
            this.Controls.Add(this.Button_CheckOut);
            this.Controls.Add(this.TextBox_High);
            this.Controls.Add(this.TextBox_Low);
            this.Controls.Add(this.TextBox_AvaliableQuantitty);
            this.Controls.Add(this.DataGridView_CartProducts);
            this.Controls.Add(this.Button_AddToCart);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox_Price);
            this.Controls.Add(this.TextBox_Quantity);
            this.Controls.Add(this.TextBox_ProductName);
            this.Controls.Add(this.TextBox_ProductId);
            this.Controls.Add(this.TextBox_CategoryId);
            this.Controls.Add(this.TextBox_CategoryName);
            this.Controls.Add(this.DataGridView_Categories);
            this.Controls.Add(this.DataGridView_Products);
            this.Name = "BuyForm";
            this.Text = "BuyForm";
            this.Load += new System.EventHandler(this.BuyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Products)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_CartProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DataGridView_Categories;
        private System.Windows.Forms.DataGridView DataGridView_Products;
        private System.Windows.Forms.TextBox TextBox_CategoryId;
        private System.Windows.Forms.TextBox TextBox_CategoryName;
        private System.Windows.Forms.TextBox TextBox_ProductId;
        private System.Windows.Forms.TextBox TextBox_ProductName;
        private System.Windows.Forms.TextBox TextBox_Quantity;
        private System.Windows.Forms.TextBox TextBox_Price;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Button_AddToCart;
        private System.Windows.Forms.DataGridView DataGridView_CartProducts;
        private System.Windows.Forms.TextBox TextBox_AvaliableQuantitty;
        private System.Windows.Forms.TextBox TextBox_Low;
        private System.Windows.Forms.TextBox TextBox_High;
        private System.Windows.Forms.Button Button_CheckOut;
        private System.Windows.Forms.Button TextBox_Home;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
    }
}