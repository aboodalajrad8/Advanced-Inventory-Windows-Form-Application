using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Advanced_InventoryApp.Models
{
    struct StorageHelper
    {
        // When I use AppDomain.CurrentDomain.BaseDirectory, it gives me the path up to the bin\Debug\net7.0-windows (or similar) folder.
        // So I used Path.Combine with "..", ".." to go up two levels to reach the project root.
        public static string ProjectRoot { get; } = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."));

        public static string StorageDirectoryPath { get; } = Path.Combine(ProjectRoot, "Storage"); // root/Storage

        public static string StorageUsersDirectoryPath { get; } = Path.Combine(StorageDirectoryPath,"Users"); // root/storage/Users

        public static string InvoicesDirectoryPath { get; } = Path.Combine(StorageDirectoryPath, "Invoices"); // root/storage/Invoices

        public static string StorageDefaultSettingFolderPath { get; } = Path.Combine(StorageDirectoryPath, "DefaultSettings"); // root/storage/DefaultSettings

        public static string AllUsersStorageFolder { get; } = Path.Combine(StorageUsersDirectoryPath, "AllUsers"); // root/storage/Users/AllUsers

        public static string LanguagesStoreFolder { get; } = Path.Combine(StorageDirectoryPath, "Transaltions"); // root/storage/Languages

        public static string CategoriesFolder { get; } = Path.Combine(StorageDirectoryPath, "Categories"); // root/storage/Categories

        public static string EmployeesFolder { get; } = Path.Combine(StorageUsersDirectoryPath, "Employees"); // root/storage/Users/Employees

        // Text File that store default balance {string type} 
        public static string DefaultCoinsFilePath { get; } = Path.Combine(StorageDefaultSettingFolderPath, "Default_Balance.txt");

        // json file that store all users in one file ,
        // that help to search for email 

        public static string AllUsersOneJsonFilePath { get; } = Path.Combine(StorageUsersDirectoryPath, "All_Users.json");

        // file that store all texts for the user {json type}
        public static string TranslateJsonFile { get; } = Path.Combine(LanguagesStoreFolder , "Transaltion.json");

        public static string AllEmployeesStoreFile { get; } = Path.Combine(EmployeesFolder, "AllEmployees.json");

        public static string AllInvoicesFile { get; } = Path.Combine(InvoicesDirectoryPath, "All_Invoices.json");

        public static string AllCategoriesFile { get; } = Path.Combine(CategoriesFolder, "Categoreis.json");
        public static void CreateDefaultFolders()
        {
            try
            {
                // Create All Default Directories 
                Directory.CreateDirectory(StorageDirectoryPath);
                Directory.CreateDirectory(StorageUsersDirectoryPath);
                Directory.CreateDirectory(StorageDefaultSettingFolderPath);
                Directory.CreateDirectory(CategoriesFolder);
                Directory.CreateDirectory(LanguagesStoreFolder);
                Directory.CreateDirectory(EmployeesFolder);
                Directory.CreateDirectory(AllUsersStorageFolder);
                Directory.CreateDirectory(InvoicesDirectoryPath);




                // Create Default Json files ! 
                if (!File.Exists(DefaultCoinsFilePath))
                {
                    File.WriteAllText(DefaultCoinsFilePath, "0.0");
                }
                if (!File.Exists(AllUsersOneJsonFilePath))
                {
                    File.WriteAllText(AllUsersOneJsonFilePath, "[]");
                }
                if (!File.Exists(AllCategoriesFile))
                {
                    Category c = new Category("Laptops", "Best Laptops !");
                    c.AddCategory();
                    List<Category> categories = new List<Category>();
                    categories.Add(c);
                    string json = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(AllCategoriesFile, json);
                }
                if (!File.Exists(AllEmployeesStoreFile))
                {
                    File.WriteAllText(AllEmployeesStoreFile, "[]");
                }
                if (!File.Exists(AllInvoicesFile))
                {
                    File.WriteAllText(AllInvoicesFile, "[]");
                }


                var jsonTranslateData = new
                {
                    en = new
                    {
                        Main_Form = new
                        {
                            ShowCategoriesButton = "Buy", 
                            Balance = "Balance - #Balance",
                            Email = "Email Address - #Email",
                            Welcome = "Welcome - #UserName",
                            LogOutButton = "Logout"
                        }
                    },
                    ar = new
                    {
                        Main_Form = new
                        {
                            ShowCategoriesButton = "شراء",
                            Balance = "الرصيد - #Balance",
                            Email = "عنوان البريد الالكتروني - #Email",
                            Welcome = "اهلا بك - #UserName",
                            LogOutButton = "تسجيل خروج"
                        }
                    }
                    
                };

                string jsonString = JsonSerializer.Serialize(jsonTranslateData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(TranslateJsonFile, jsonString);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating default folders | files : {ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
