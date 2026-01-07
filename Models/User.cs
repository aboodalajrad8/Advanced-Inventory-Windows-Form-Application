using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Advanced_InventoryApp.Models
{
    /// <summary>
    /// Class Represent The User Model
    /// <see> https://t.me/aboodalajrad8 </see>
    /// </summary>
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public double Balance { get; set; }
        public string Role { get; set; }
        public string Language { get; set; } = "en";
        public User()
        {
            
        }
        /// <summary>
        /// Define A New User With Name , Email And password
        /// </summary>
        /// <param name="Name">user full name</param>
        /// <param name="Email">user email address</param>
        /// <param name="password">user password</param>
        public User(string Name , string Email , string password)
        {
            // compute project root like Login.CreateDefaultFolders
            // string basePath = AppDomain.CurrentDomain.BaseDirectory;
            // string projectPath = Path.GetFullPath(Path.Combine(basePath, "..", ".."));


            string BalancePath = StorageHelper.DefaultCoinsFilePath;
            double defaultBalance = 0;
            if (File.Exists(BalancePath))
            {
                string defaultbalanceString = File.ReadAllText(BalancePath);
                double.TryParse(defaultbalanceString, out defaultBalance);
            }

            // New User Info ( this )
            this.Id = Guid.NewGuid();
            this.Balance = defaultBalance;
            this.Name = Name;
            this.Email = Email;
            this.Password = password;
            this.Role = Roles.user.ToString();
        }
        /// <summary>
        /// Save User Data To The Storage Folder As A Json File
        /// </summary>
        /// <code> User user = new User("Abdullah ALjrad", "abodabdu799@gmail.com" , "123456789").SaveUser(); </code>
        /// <see> https://t.me/aboodalajrad8 </see>
        public void SaveUser()
        {
            try
            {
                // compute project root like Login.CreateDefaultFolders
                // string basePath = AppDomain.CurrentDomain.BaseDirectory;
                // string projectPath = Path.GetFullPath(Path.Combine(basePath, "..", ".."));

                // Get All Users Storage Folder Path With Storage Helper Struct ! 
                string innerPath = StorageHelper.AllUsersStorageFolder; // root/storage/Users/AllUsers

                // Double Check if the folder not exist ! 
                if (!Directory.Exists(innerPath))
                {
                    Directory.CreateDirectory(innerPath);
                }

                // get the user file path ProjectRoot/Storage/Users/AllUsers/{USERID}.json
                string userFilePath = Path.Combine(innerPath, $"{this.Id}.json");

                // get the email list path ProjectRoot/Storage/Users/All_Users.json
                string EmailListPath = StorageHelper.AllUsersOneJsonFilePath;

                // Ensure emails.json exists and is at least an empty array (Double Check !)
                if (!File.Exists(EmailListPath))
                {
                    File.WriteAllText(EmailListPath, "[]");
                }


                // Read the email list file >....
                string usersEmailsList = File.ReadAllText(EmailListPath);

                // Check If the user email list file empty , that cause error when we store new user info inside ! 
                // So we double check if the users list empty or not 
                if (string.IsNullOrWhiteSpace(usersEmailsList))
                {
                    usersEmailsList = "[]";
                }

                // deserialize the email list (Convert As json) >....
                List<EmailMap> emails = JsonSerializer.Deserialize<List<EmailMap>>(usersEmailsList) ?? new List<EmailMap>();

                // Make sure the email not exists before adding new user >....
                if (!emails.Exists(e => string.Equals(e.Email, Email, StringComparison.OrdinalIgnoreCase)))
                {
                    emails.Add(new EmailMap { Id = Id.ToString() , Email = Email});
                    // add new email to the email list >....
                    string json = JsonSerializer.Serialize(emails, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(EmailListPath, json);

                    // Adding new user to his own directory path 
                    // this = User u = new User(); 
                    // So The Class Store Itself Data >....
                    string userJson = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(userFilePath, userJson);

                    MessageBox.Show("Registration successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Email already exists
                    MessageBox.Show("Email already exists.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // show the error when adding new user >....
                MessageBox.Show("Error Adding New User : " + ex.Message);  
            }
        }

        public static User LoadUserInfo(string UserId)
        {
            try
            {
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{UserId}.json");
                string json = File.ReadAllText(UserFilePath);
                return JsonSerializer.Deserialize<User>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading User Info From UserID.json file " + ex.Message + "!", "Info Error");
            }
            return null;
        }

        public static void UpdateUserLanguage(User user , string NewLanguage)
        {
            try
            {
                user.Language = NewLanguage;
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{user.Id}.json");
                string json = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UserFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Changing User Language " + ex.Message);
            }
        }

        public void AddBalance(User user , double amount)
        {
            try
            {
                user.Balance += amount;
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{user.Id}.json");
                string json = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UserFilePath , json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Adding Balance To User Account " + ex.Message , "Adding Balance Error");
            }
        }

        public void BalanceDeduction(User user , double amount)
        {
            try
            {
                user.Balance -= amount;
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{user.Id}.json");
                string json = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UserFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Deducting Balance From User Account " + ex.Message, "Deducting Balance Error");
            }
        }

        public static void ChangeUserRole(User user , string NewRole)
        {
            try
            {
                user.Role = NewRole;
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{user.Id}.json");
                string json = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UserFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Changing User Role " + ex.Message , "Changing Role Error");
            }
        }

        public static void DeleteUser(User user)
        {
            try
            {
                var Id = user.Id;
                string UserFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{user.Id}.json");
                File.Delete(UserFilePath);
                string AllEmailsPath = StorageHelper.AllUsersOneJsonFilePath;
                List<EmailMap> json = JsonSerializer.Deserialize<List<EmailMap>>(AllEmailsPath);
                json.RemoveAll(emailMap => emailMap.Id == Id.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Deleting User " + ex.Message , "deleting user error");
            }
        }

    }
    
    
}