namespace Advanced_InventoryApp
{
    partial class CategoryManage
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
            this.TextBox_Category = new System.Windows.Forms.TextBox();
            this.Button_AddCategory = new System.Windows.Forms.Button();
            this.Button_EditCategory = new System.Windows.Forms.Button();
            this.Button_DeleteCategory = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TextBox_Descreption = new System.Windows.Forms.TextBox();
            this.TextBox_ID = new System.Windows.Forms.TextBox();
            this.TextBox_NewCategoryName = new System.Windows.Forms.TextBox();
            this.TextBox_NewCategoryDescreption = new System.Windows.Forms.TextBox();
            this.labeel_Name = new System.Windows.Forms.Label();
            this.Label_Descreption = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Buuton_ProuductsManage = new System.Windows.Forms.Button();
            this.Button_BalanceManage = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView_Categories
            // 
            this.DataGridView_Categories.AllowUserToAddRows = false;
            this.DataGridView_Categories.AllowUserToDeleteRows = false;
            this.DataGridView_Categories.AllowUserToOrderColumns = true;
            this.DataGridView_Categories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Categories.Location = new System.Drawing.Point(0, 0);
            this.DataGridView_Categories.Name = "DataGridView_Categories";
            this.DataGridView_Categories.ReadOnly = true;
            this.DataGridView_Categories.RowHeadersWidth = 51;
            this.DataGridView_Categories.RowTemplate.Height = 24;
            this.DataGridView_Categories.Size = new System.Drawing.Size(385, 208);
            this.DataGridView_Categories.TabIndex = 0;
            this.DataGridView_Categories.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Categories_CellContentClick);
            this.DataGridView_Categories.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Categories_CellDoubleClick);
            // 
            // TextBox_Category
            // 
            this.TextBox_Category.Location = new System.Drawing.Point(627, 45);
            this.TextBox_Category.Name = "TextBox_Category";
            this.TextBox_Category.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Category.TabIndex = 1;
            // 
            // Button_AddCategory
            // 
            this.Button_AddCategory.Location = new System.Drawing.Point(15, 415);
            this.Button_AddCategory.Name = "Button_AddCategory";
            this.Button_AddCategory.Size = new System.Drawing.Size(75, 23);
            this.Button_AddCategory.TabIndex = 2;
            this.Button_AddCategory.Text = "Add";
            this.Button_AddCategory.UseVisualStyleBackColor = true;
            this.Button_AddCategory.Click += new System.EventHandler(this.Button_AddCategory_Click);
            // 
            // Button_EditCategory
            // 
            this.Button_EditCategory.Location = new System.Drawing.Point(627, 250);
            this.Button_EditCategory.Name = "Button_EditCategory";
            this.Button_EditCategory.Size = new System.Drawing.Size(75, 23);
            this.Button_EditCategory.TabIndex = 3;
            this.Button_EditCategory.Text = "Edit";
            this.Button_EditCategory.UseVisualStyleBackColor = true;
            this.Button_EditCategory.Click += new System.EventHandler(this.Button_EditCategory_Click);
            // 
            // Button_DeleteCategory
            // 
            this.Button_DeleteCategory.Location = new System.Drawing.Point(468, 250);
            this.Button_DeleteCategory.Name = "Button_DeleteCategory";
            this.Button_DeleteCategory.Size = new System.Drawing.Size(75, 23);
            this.Button_DeleteCategory.TabIndex = 4;
            this.Button_DeleteCategory.Text = "Delete";
            this.Button_DeleteCategory.UseVisualStyleBackColor = true;
            this.Button_DeleteCategory.Click += new System.EventHandler(this.Button_DeleteCategory_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(423, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Category u choose";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(423, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Category Desecreption";
            // 
            // TextBox_Descreption
            // 
            this.TextBox_Descreption.Location = new System.Drawing.Point(627, 115);
            this.TextBox_Descreption.Multiline = true;
            this.TextBox_Descreption.Name = "TextBox_Descreption";
            this.TextBox_Descreption.Size = new System.Drawing.Size(100, 22);
            this.TextBox_Descreption.TabIndex = 8;
            // 
            // TextBox_ID
            // 
            this.TextBox_ID.Enabled = false;
            this.TextBox_ID.Location = new System.Drawing.Point(627, 186);
            this.TextBox_ID.Multiline = true;
            this.TextBox_ID.Name = "TextBox_ID";
            this.TextBox_ID.ReadOnly = true;
            this.TextBox_ID.Size = new System.Drawing.Size(100, 22);
            this.TextBox_ID.TabIndex = 9;
            // 
            // TextBox_NewCategoryName
            // 
            this.TextBox_NewCategoryName.Location = new System.Drawing.Point(11, 331);
            this.TextBox_NewCategoryName.Name = "TextBox_NewCategoryName";
            this.TextBox_NewCategoryName.Size = new System.Drawing.Size(122, 22);
            this.TextBox_NewCategoryName.TabIndex = 10;
            // 
            // TextBox_NewCategoryDescreption
            // 
            this.TextBox_NewCategoryDescreption.Location = new System.Drawing.Point(155, 331);
            this.TextBox_NewCategoryDescreption.Multiline = true;
            this.TextBox_NewCategoryDescreption.Name = "TextBox_NewCategoryDescreption";
            this.TextBox_NewCategoryDescreption.Size = new System.Drawing.Size(188, 65);
            this.TextBox_NewCategoryDescreption.TabIndex = 11;
            // 
            // labeel_Name
            // 
            this.labeel_Name.AutoSize = true;
            this.labeel_Name.Location = new System.Drawing.Point(11, 298);
            this.labeel_Name.Name = "labeel_Name";
            this.labeel_Name.Size = new System.Drawing.Size(44, 16);
            this.labeel_Name.TabIndex = 12;
            this.labeel_Name.Text = "Name";
            this.labeel_Name.Visible = false;
            // 
            // Label_Descreption
            // 
            this.Label_Descreption.AutoSize = true;
            this.Label_Descreption.Location = new System.Drawing.Point(152, 298);
            this.Label_Descreption.Name = "Label_Descreption";
            this.Label_Descreption.Size = new System.Drawing.Size(80, 16);
            this.Label_Descreption.TabIndex = 13;
            this.Label_Descreption.Text = "Descreption";
            this.Label_Descreption.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Adding New Category";
            // 
            // Buuton_ProuductsManage
            // 
            this.Buuton_ProuductsManage.Location = new System.Drawing.Point(494, 373);
            this.Buuton_ProuductsManage.Name = "Buuton_ProuductsManage";
            this.Buuton_ProuductsManage.Size = new System.Drawing.Size(127, 23);
            this.Buuton_ProuductsManage.TabIndex = 15;
            this.Buuton_ProuductsManage.Text = "Manage Products";
            this.Buuton_ProuductsManage.UseVisualStyleBackColor = true;
            this.Buuton_ProuductsManage.Click += new System.EventHandler(this.Buuton_ProuductsManage_Click);
            // 
            // Button_BalanceManage
            // 
            this.Button_BalanceManage.Location = new System.Drawing.Point(636, 373);
            this.Button_BalanceManage.Name = "Button_BalanceManage";
            this.Button_BalanceManage.Size = new System.Drawing.Size(127, 23);
            this.Button_BalanceManage.TabIndex = 16;
            this.Button_BalanceManage.Text = "Manage Balance";
            this.Button_BalanceManage.UseVisualStyleBackColor = true;
            this.Button_BalanceManage.Click += new System.EventHandler(this.Button_BalanceManage_Click);
            // 
            // CategoryManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Button_BalanceManage);
            this.Controls.Add(this.Buuton_ProuductsManage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Label_Descreption);
            this.Controls.Add(this.labeel_Name);
            this.Controls.Add(this.TextBox_NewCategoryDescreption);
            this.Controls.Add(this.TextBox_NewCategoryName);
            this.Controls.Add(this.TextBox_ID);
            this.Controls.Add(this.TextBox_Descreption);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Button_DeleteCategory);
            this.Controls.Add(this.Button_EditCategory);
            this.Controls.Add(this.Button_AddCategory);
            this.Controls.Add(this.TextBox_Category);
            this.Controls.Add(this.DataGridView_Categories);
            this.Name = "CategoryManage";
            this.Text = "CategoryManage";
            this.Load += new System.EventHandler(this.CategoryManage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Categories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DataGridView_Categories;
        private System.Windows.Forms.TextBox TextBox_Category;
        private System.Windows.Forms.Button Button_AddCategory;
        private System.Windows.Forms.Button Button_EditCategory;
        private System.Windows.Forms.Button Button_DeleteCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TextBox_Descreption;
        private System.Windows.Forms.TextBox TextBox_ID;
        private System.Windows.Forms.TextBox TextBox_NewCategoryName;
        private System.Windows.Forms.TextBox TextBox_NewCategoryDescreption;
        private System.Windows.Forms.Label labeel_Name;
        private System.Windows.Forms.Label Label_Descreption;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Buuton_ProuductsManage;
        private System.Windows.Forms.Button Button_BalanceManage;
    }
}