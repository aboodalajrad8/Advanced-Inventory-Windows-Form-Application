using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Serialization;

namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    public partial class ProductsManageForm : Form
    {
        private string _categoriesPath = StorageHelper.AllCategoriesFile;

        public ProductsManageForm()
        {

            InitializeComponent();
        }

       
        private void DataGridView_Products_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DataGridView_Products.Rows[e.RowIndex];
                TextBox_ProductId.Text = row.Cells["Id"].Value.ToString();
                TextBox_Name.Text = row.Cells["Name"].Value.ToString();
                TextBox_Price.Text = row.Cells["Price"].Value.ToString();
                TextBox_Low.Text = row.Cells["low"].Value.ToString();
                TextBox_High.Text = row.Cells["High"].Value.ToString();
                TextBox_Quantity.Text = row.Cells["Quantity"].Value.ToString();
                //TextBox_Date.Text = row.Cells["Date"].Value.ToString();
                TextBox_CompanyName.Text = row.Cells["CompanyName"].Value.ToString();
            }
        }


        private void LoadCategories() 
        {
           
        }

        private void ProductsManageForm_Load(object sender, EventArgs e)
        {
            refreshAllCategories();
            LoadCategories();
        }

        private void Button_SaveProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string name = TextBox_Name.Text;
                double Price = double.Parse(TextBox_Price.Text);
                int low = int.Parse(TextBox_Low.Text);
                int high = int.Parse(TextBox_High.Text);
                int quantity = int.Parse(TextBox_Quantity.Text);
                string company = TextBox_CompanyName.Text;

                if ((low > high))
                {
                    MessageBox.Show("Sorry , U Can't set lowest bigger than higher request quantitiy !", "Adding new product");
                    return;
                }
                if (!(high <= quantity))
                {
                    MessageBox.Show("The highest request number should'nt be bigger than all product quantity avaliable !", "Adding new product");
                    return;
                }
                Product product = new Product
                {
                    Name = name,
                    Price = Price,
                    Low = low,
                    High = high,
                    Quantity = quantity,
                    CompanyName = company
                };
                if (TextBox_CategoryId.Text == null)
                {
                    MessageBox.Show("Select Category First !");
                    return;
                }

                Guid d = Guid.Parse(TextBox_CategoryId.Text);

                product.AddProductByCategoryId(d, product);
                refreshAllCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorry , an error hapend while adding new product to the category : " + ex.Message);
                return;
            }

        }


        private void ShowProductsByCategoryName(string categoryName)
        {
            try
            {
                string json = File.ReadAllText(_categoriesPath);
                List<Category> categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
                var category = categories.FirstOrDefault(c => c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

                if (category == null)
                {
                    MessageBox.Show($"Category '{categoryName}' not found!");
                    DataGridView_Products.DataSource = null;
                    return;
                }
                DataGridView_Products.DataSource = null;
                DataGridView_Products.DataSource = category.Products;
                DataGridView_Products.Columns["Id"].HeaderText = "Product ID";
                DataGridView_Products.Columns["Name"].HeaderText = "Product Name";
                DataGridView_Products.Columns["Price"].HeaderText = "Price";
                DataGridView_Products.Columns["Low"].HeaderText = "Minimum Quantity";
                DataGridView_Products.Columns["High"].HeaderText = "Maximum Quantity";
                DataGridView_Products.Columns["Quantity"].HeaderText = "Quantity";
                DataGridView_Products.Columns["Date"].HeaderText = "Date";
                DataGridView_Products.Columns["CompanyName"].HeaderText = "Company Name";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorry , an error hapend while Showing products  : " + ex.Message);
                return;
            }
        }

        private void DataGridView_Categories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void refreshAllCategories() 
        {
            try
            {
                string AllCategories = File.ReadAllText(_categoriesPath);
                List<Category> json = JsonSerializer.Deserialize<List<Category>>(AllCategories) ?? new List<Category>();
                DataGridView_Categories.DataSource = json;
                DataGridView_Categories.Columns["Name"].HeaderText = "Category Name !";
                DataGridView_Categories.Columns["Id"].HeaderText = "Category Id !";
                DataGridView_Categories.Columns["Name"].Visible = true;
                DataGridView_Categories.Columns["Id"].Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Whiel Refreshing Categories !" + ex.Message, "Refreshing Categories Error !");
                return;
            }
        }

        private void DataGridView_Categories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                refreshAllCategories();
                DataGridViewRow row = DataGridView_Categories.Rows[e.RowIndex];
                string CategoryName = row.Cells["Name"].Value.ToString();
                string CategoryDesecreption = row.Cells["Descreption"].Value.ToString();
                string CategoryId = row.Cells["Id"].Value.ToString();
                TextBox_CategoryName.Text = CategoryName;
                TextBox_CategoryId.Text = CategoryId;
                ShowProductsByCategoryName(CategoryName);
            }
        }

        private void DataGridView_Products_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Button_EditProduct_Click(object sender, EventArgs e)
        {
            try
            {
                string ProductName = TextBox_Name.Text;
                string CompanyName = TextBox_CompanyName.Text;
                string Lowest = TextBox_Low.Text;
                string Highest = TextBox_High.Text;
                string quantity = TextBox_Quantity.Text;
                string price = TextBox_Price.Text;

                if (!(int.Parse(Lowest) <= int.Parse(Highest)))
                {
                    MessageBox.Show("U can't set the product lowest request number more than highest number ! ");
                    return;
                }
                if (!(int.Parse(Highest) <= int.Parse(quantity)))
                {
                    MessageBox.Show("U can't set the product max request number more than total quantity ! ");
                    return;
                }
                if (ProductName != null && CompanyName != null && Lowest != null && Highest != null && quantity != null && price != null)
                {
                    string Categories = File.ReadAllText(_categoriesPath);
                    List<Category> categories = JsonSerializer.Deserialize<List<Category>>(Categories) ?? new List<Category>();
                    var category = categories.FirstOrDefault(c => c.Name.Equals(TextBox_CategoryName.Text, StringComparison.OrdinalIgnoreCase));
                    List<Product> product = category.Products ?? new List<Product>();
                    var selectedProduct = product.FirstOrDefault(c => c.Id.ToString() == TextBox_ProductId.Text);
                    selectedProduct.Name = ProductName;
                    selectedProduct.CompanyName = CompanyName;
                    selectedProduct.Low = int.Parse(Lowest);
                    selectedProduct.High = int.Parse(Highest);
                    selectedProduct.Quantity = int.Parse(quantity);
                    selectedProduct.Price = double.Parse(price);

                    string NewJson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(_categoriesPath, NewJson);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Editing the product info : " + ex.Message  , "Error Editing product ");
                return;
            }
        }

        private void TextBox_CategoryName_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox_CategoryId_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
