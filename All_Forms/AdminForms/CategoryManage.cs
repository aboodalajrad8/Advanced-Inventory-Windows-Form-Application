using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using Advanced_InventoryApp.All_Forms.AdminForms;

namespace Advanced_InventoryApp
{
    public partial class CategoryManage : Form
    {
        private string _categoriesPath = StorageHelper.AllCategoriesFile;
        public CategoryManage()
        {
            InitializeComponent();
        }

        private void DataGridView_Categories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CategoryManage_Load(object sender, EventArgs e)
        {
            refreshDatagridView();
        }

        private void Button_EditCategory_Click(object sender, EventArgs e)
        {
            if (TextBox_Category.Enabled == false && TextBox_Descreption.Enabled == false)
            {
                refreshDatagridView();
                TextBox_Category.Enabled = true;
                TextBox_Descreption.Enabled = true;
                MessageBox.Show("U can now edit the category by changing the textboxes here !", "Editing category !");
            }
            else if (TextBox_Category.Enabled == true && TextBox_Descreption.Enabled == true)
            {
                string newCategoryName = TextBox_Category.Text;
                string newCategoryDescreption = TextBox_Descreption.Text;
                Guid CategoryId = Guid.Parse(TextBox_ID.Text);
                Category ca = new Category();
                ca.EditCategoryByID(CategoryId , newCategoryName , newCategoryDescreption);
                refreshDatagridView();
            }

        }

        private void Button_DeleteCategory_Click(object sender, EventArgs e)
        {
            string CategoryName = TextBox_Category.Text;
            string CategoryId = TextBox_ID.Text;
            Guid Id = Guid.Parse(TextBox_ID.Text);
            Category ca = new Category();
            ca.DeleteCategoryById(Id);
            refreshDatagridView();
        }

        private void Button_AddCategory_Click(object sender, EventArgs e)
        {
            if (TextBox_NewCategoryName.Enabled == false && TextBox_NewCategoryDescreption.Enabled == false)
            {
                refreshDatagridView();
                TextBox_NewCategoryName.Enabled = true;
                TextBox_NewCategoryDescreption.Enabled = true;
                Label_Descreption.Visible = true;
                labeel_Name.Visible = true;
                MessageBox.Show("U can now add new category ! ");
                return;
            }
            string NewCategoryName = TextBox_NewCategoryName.Text;
            string NewCategoryDescreption = TextBox_NewCategoryDescreption.Text;

            if (NewCategoryName != null && NewCategoryDescreption != null)
            {
                Category ca = new Category(NewCategoryName, NewCategoryDescreption);
                ca.AddCategory();
                TextBox_NewCategoryName.Text = null;
                TextBox_NewCategoryDescreption.Text = null;
                TextBox_NewCategoryName.Enabled = false;
                TextBox_NewCategoryDescreption.Enabled = false;
                Label_Descreption.Visible = false;
                labeel_Name.Visible = false;
                refreshDatagridView();
            }
            else 
            {
                MessageBox.Show("Enter Both Name And Descreption !" , "Adding New Category ");
            }
        }



        private void DataGridView_Categories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                refreshDatagridView();
                DataGridViewRow row = DataGridView_Categories.Rows[e.RowIndex];
                string CategoryName = row.Cells["Name"].Value.ToString();
                string CategoryDesecreption = row.Cells["Descreption"].Value.ToString();
                string CategoryId = row.Cells["Id"].Value.ToString();
                TextBox_Category.Text = CategoryName;
                TextBox_Descreption.Text = CategoryDesecreption;
                TextBox_ID.Text = CategoryId;
            }
        }

        private void refreshDatagridView()
        {
            string AllCategories = File.ReadAllText(_categoriesPath);
            List<Category> json = JsonSerializer.Deserialize<List<Category>>(AllCategories) ?? new List<Category>();
            DataGridView_Categories.DataSource = json;
            DataGridView_Categories.Columns["Name"].HeaderText = "Category Name !";
            DataGridView_Categories.Columns["Id"].HeaderText = "Category Id !";
            DataGridView_Categories.Columns["Name"].Visible = true;
            DataGridView_Categories.Columns["Id"].Visible = true;
            DataGridView_Categories.Columns["Descreption"].Visible = true;
            TextBox_Category.Enabled = false;
            TextBox_Descreption.Enabled = false;
            TextBox_Category.Text = null;
            TextBox_Descreption.Text = null;
            TextBox_NewCategoryName.Enabled = false;
            TextBox_NewCategoryDescreption.Enabled = false;
            TextBox_NewCategoryName.Text = null;
            TextBox_NewCategoryDescreption.Text = null;
        }

        private void Buuton_ProuductsManage_Click(object sender, EventArgs e)
        {
            ProductsManageForm p = new ProductsManageForm();
            p.ShowDialog();

            this.Hide();
        }

        private void Button_BalanceManage_Click(object sender, EventArgs e)
        {
            BalanceManageForm p = new BalanceManageForm();
            p.ShowDialog();

            this.Hide();
        }
    }
}
