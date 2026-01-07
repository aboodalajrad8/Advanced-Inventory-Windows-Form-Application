using Advanced_InventoryApp.Models;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Advanced_InventoryApp.All_Forms.UserForms
{
    public partial class BuyForm : Form
    {
        private string _categoriesPath = StorageHelper.AllCategoriesFile;
        private User _Info;
        private List<CartItem> _Cart = new List<CartItem>();

        private IcartService _cartService = new CartService();
        private IInvoiceService _invoiceService = new InvoiceService();

        //public BuyForm()
        //{

        //    InitializeComponent();
        //}
        public BuyForm(User user)
        {
            _Info = user;

            InitializeComponent();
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



        private void DataGridView_Products_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = DataGridView_Products.Rows[e.RowIndex];
                TextBox_ProductId.Text = row.Cells["Id"].Value.ToString();
                TextBox_ProductName.Text = row.Cells["Name"].Value.ToString();
                TextBox_Price.Text = row.Cells["Price"].Value.ToString();
                TextBox_AvaliableQuantitty.Text = row.Cells["Quantity"].Value.ToString();
                TextBox_Low.Text = row.Cells["low"].Value.ToString();
                TextBox_High.Text = row.Cells["High"].Value.ToString();
                TextBox_Quantity.Text = "0";
                //TextBox_Date.Text = row.Cells["Date"].Value.ToString();
                //TextBox_CompanyName.Text = row.Cells["CompanyName"].Value.ToString();

            }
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
                MessageBox.Show("Error Whiel Refreshing Categories ! " +ex.Message, "Refreshing Categories Error !");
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

        private void BuyForm_Load(object sender, EventArgs e)
        {
            refreshAllCategories();
        }

        private void Button_AddToCart_Click(object sender, EventArgs e)
        {
            Guid ProductId = Guid.Parse(TextBox_ProductId.Text);
            string name = TextBox_ProductName.Text;
            double pricePerUnit = double.Parse(TextBox_Price.Text);
            int Quantity = int.Parse(TextBox_Quantity.Text);
            int availableQuantity = int.Parse(TextBox_AvaliableQuantitty.Text);
            double totalPrice = pricePerUnit * Quantity;
            int Low = int.Parse(TextBox_Low.Text);
            int High = int.Parse(TextBox_High.Text);

            if (Quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Quantity > availableQuantity)
            {
                MessageBox.Show("Requested quantity exceeds available stock.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Quantity < Low || Quantity > High)
            {
                MessageBox.Show($"Quantity must be between {Low} and {High}.", "Quantity Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartItem item = new CartItem
            {
                ProductId = ProductId,
                Name = name,
                Quantity = Quantity,
                Price = pricePerUnit,
                TotalPrice = totalPrice
            };

            AddToCart(item);

            int newAvailableQuantity = availableQuantity - Quantity;
            TextBox_AvaliableQuantitty.Text = newAvailableQuantity.ToString();
        }

        private void AddToCart(CartItem item)
        {
            _Cart.Add(item);
            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            DataGridView_CartProducts.DataSource = null;
            DataGridView_CartProducts.DataSource = _Cart;

            DataGridView_CartProducts.Columns["ProductId"].HeaderText = "Product ID";
            DataGridView_CartProducts.Columns["Name"].HeaderText = "Product Name";
            DataGridView_CartProducts.Columns["Quantity"].HeaderText = "Quantity";
            DataGridView_CartProducts.Columns["Price"].HeaderText = "Unit Price";
            DataGridView_CartProducts.Columns["TotalPrice"].HeaderText = "Total Price";
        }

        private void Button_CheckOut_Click(object sender, EventArgs e)
        {

            if (_Cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Checkout Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _Cart.Clear();
                RefreshCartGrid();
                return;
            }
            double totalAmount = _Cart.Sum(i => i.TotalPrice);

            if (_Info.Balance < totalAmount)
            {
                MessageBox.Show($"Sorry , ur balance not enough , you should have {totalAmount - _Info.Balance} more to buy this products !");
                _Cart.Clear();
                RefreshCartGrid();
                return;
            }
            else
            {
                User u = _Info;
                u.BalanceDeduction(_Info , totalAmount);
            }

                Invoice invoice = new Invoice
                {
                    InvoiceId = Guid.NewGuid(),
                    UserId = _Info.Id,
                    Date = DateTime.Now,
                    Items = new List<CartItem>(_Cart)
                };
            _invoiceService.SaveInvoice(invoice);

            string report = _invoiceService.GenerateeReport(invoice);
            MessageBox.Show(report , "Buy report !");

            _Cart.Clear();

            RefreshCartGrid();


        }

        private void TextBox_Home_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(_Info);
            mainForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
