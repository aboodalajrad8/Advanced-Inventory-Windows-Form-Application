using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static Advanced_InventoryApp.Models.CategoryAlreadyExists;

namespace Advanced_InventoryApp.Models
{
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string Descreption { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();

        private readonly string _Path = StorageHelper.AllCategoriesFile;

        public Category()
        {
            
        }

        public Category(string name, string descreption)
        {
            this.Id = Guid.NewGuid();
            this.Name = name;
            this.Descreption = descreption;
        }

        public void AddCategory()
        {
            try
            {
                if (!File.Exists(_Path))
                {
                    File.WriteAllText(_Path, "[]");
                }

                string json = File.ReadAllText(_Path);
                List<Category> categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
                foreach (Category category in categories)
                {
                    if (category.Name == this.Name)
                    {
                        throw new CategoryAlreadyExists($"Sorry, This category {this.Name} already exists!");
                    }
                }
                var NewCategory = new Category(this.Name, this.Descreption)
                {
                    Products = new List<Product>()
                };

                categories.Add(NewCategory);

                // احفظ التغييرات
                string newJson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_Path, newJson);

                MessageBox.Show("Category added successfully!", "Adding Category");
            }
            catch (CategoryAlreadyExists ex)
            {
                MessageBox.Show("Error while adding new category: " + ex.Message, "Adding Category");
            }
        }

        public void RemoveCategoryByName(string name) 
        {
            try
            {
                string Categories = File.ReadAllText(_Path);
                var categories = JsonSerializer.Deserialize<List<Category>>(Categories);
                if (categories == null)
                {
                    throw new CategoryNotFoundException($"The category you try to delete : {name} not found in {_Path}");
                }
                categories.RemoveAll(category => category.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                string json = JsonSerializer.Serialize(categories);
                File.WriteAllText(_Path, json);
            }
            catch (CategoryNotFoundException ex)
            {
                MessageBox.Show("Category Not Found " + ex.Message , "Error Deleting Category");
            }
        }

        public void DeleteCategoryById(Guid idToDelete)
        {
            try
            {
                string categoriesJson = File.ReadAllText(_Path);
                var categories = JsonSerializer.Deserialize<List<Category>>(categoriesJson) ?? new List<Category>();
                var category = categories.FirstOrDefault(c => c.Id == idToDelete);
                if (category == null)
                {
                    MessageBox.Show($"Category with id {idToDelete} not found!");
                    return;
                }
                categories.Remove(category);
                string newJson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_Path, newJson);

                MessageBox.Show("Category deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting category: " + ex.Message);
            }
        }

        public void EditCategoryNameByName(string name , string NewName)
        {
            try
            {
                if (name == NewName)
                {
                    return;
                }
                string Categories = File.ReadAllText(_Path);
                var categories = JsonSerializer.Deserialize<List<Category>>(Categories);
                bool found = false;
                if (categories == null)
                {
                    throw new CategoryNotFoundException($"The category you try to Edit : {name} not found in {_Path}");
                }
                foreach (var Ca in categories)
                {
                    if (Ca.Name == name)
                    {
                        Ca.Name = NewName;
                        found = true;
                        break;
                    }
                    if (found != false)
                    {
                        string newjson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(_Path , newjson);
                    }
                }
            }
            catch (CategoryNotFoundException ex)
            {
                MessageBox.Show("Sorry " + ex.Message, "Editing Category Name");
                return;
            }
            
        }

        public void EditCategoryDescreptionByName(string name , string NewDescreption)
        {
            try
            {

                string Categories = File.ReadAllText(_Path);
                var categories = JsonSerializer.Deserialize<List<Category>>(Categories);
                bool found = false;
                if (categories == null)
                {
                    throw new CategoryNotFoundException($"The category you try to Edit : {name} not found in {_Path}");
                }
                foreach (var Ca in categories)
                {
                    if (Ca.Name == name)
                    {
                        Ca.Descreption = NewDescreption;
                        found = true;
                        break;
                    }
                    if (found != false)
                    {
                        string newjson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(_Path, newjson);
                    }
                }
            }
            catch (CategoryNotFoundException ex)
            {
                MessageBox.Show("Sorry " + ex.Message, "Editing Category Descreption");
                return;
            }
        }
        public void EditCategoryByID(Guid IdE, string newName, string newDescription)
        {
            try
            {
                string CategoriesJson = File.ReadAllText(_Path);
                var categories = JsonSerializer.Deserialize<List<Category>>(CategoriesJson) ?? new List<Category>();
                var category = categories.FirstOrDefault(c => c.Id == IdE);

                if (category == null)
                {
                    throw new CategoryNotFoundException($"The category with id: {IdE} not found in {_Path}");
                }
                category.Name = newName;
                category.Descreption = newDescription;
                string newJson = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_Path, newJson);
                MessageBox.Show("Category updated successfully!", "Editing Category");
            }
            catch (CategoryNotFoundException ex)
            {
                MessageBox.Show("Sorry " + ex.Message, "Editing Category");
            }
        }
    }
}
