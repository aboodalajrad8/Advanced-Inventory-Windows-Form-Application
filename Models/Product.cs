using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Advanced_InventoryApp.Models.CategoryAlreadyExists;

namespace Advanced_InventoryApp.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public double Price { get; set; }
        public int Low {  get; set; }
        public int High { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string CompanyName { get; set; }

        public Product()
        {

        }
        public void AddProduct(Category category , string name , double price , int low , int high , string company , int qty)
        {
            try
            {
                string categoriesText = File.ReadAllText(StorageHelper.AllCategoriesFile);


                if (category == null)
                {
                    throw new CategoryNotFoundException($"The category you try to add products in not found ");
                }

                var product = new Product
                {
                    Name = name,
                    Price = price,
                    Low = low,
                    High = high,
                    Quantity = qty,
                    CompanyName = company,
                };

                category.Products.Add(product);

            }
            catch (CategoryNotFoundException ex)
            {
                MessageBox.Show("Error Adding product to category " + ex.Message, "Adding Product Error");
            }
            catch (Exception ex) {
                MessageBox.Show("Error Adding product to category " + ex.Message, "Adding Product Error");
            }

        }

        public void AddProductByCategoryId(Guid Id , Product product)
        {
            try
            {
                string AllCategoriesJsonFile = StorageHelper.AllCategoriesFile;
                if (!File.Exists(AllCategoriesJsonFile)) { File.WriteAllText(AllCategoriesJsonFile, "[]"); }
                string json = File.ReadAllText(AllCategoriesJsonFile);
                List<Category> listCat = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
                var exist = listCat.FirstOrDefault(c => c.Id == Id);
                if (exist == null)
                {
                    MessageBox.Show("Category With Id " + Id + "Not Found !", "Adding product Error !");
                    return;
                }

                exist.Products.Add(product);

                string NewJson = JsonSerializer.Serialize(listCat, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(AllCategoriesJsonFile, NewJson);

                MessageBox.Show("Product Added Successfully ! ");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Addind New Product ! " + ex.Message , "Adding Product Error !");
                return;
            }
        }

        public void EditProductByCategoryId(Guid categoryId)
        {

        }

    }


}
