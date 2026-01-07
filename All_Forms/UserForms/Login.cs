
using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Advanced_InventoryApp
{
    public partial class Login : Form
    {
        
        public Login()
        {
            InitializeComponent();
        }
        
        private void Button_Login_Click(object sender, EventArgs e)
        {
            //
            string AdminAllFormsFile = Path.Combine(StorageHelper.ProjectRoot , "All_Forms" , "AdminForms" , "admin_login_info.txt");
            string[] AdminInfo = File.ReadAllLines(AdminAllFormsFile);
            // Login Button Click Event
            // validate user login credentials when user click on this button
            string email = TextBox_Email.Text;
            string password = TextBox_Password.Text;
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            } else
            {
                try
                {

                    //
                    if (email == AdminInfo[0] && password == AdminInfo[1])
                    {
                        AdminForm ad = new AdminForm();
                        ad.Show();

                        this.Hide();

                        return;
                    }
                    //


                    string EmailsListPath = StorageHelper.AllUsersOneJsonFilePath;
                    if (!File.Exists(EmailsListPath))
                    {
                        MessageBox.Show("No users registered.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string emailsData = File.ReadAllText(EmailsListPath);
                    var emailMaps = JsonSerializer.Deserialize<List<EmailMap>>(emailsData) ?? new List<EmailMap>();

                    var found = emailMaps.FirstOrDefault(m => string.Equals(m.Email, email, StringComparison.OrdinalIgnoreCase));
                    if (found != null)
                    {
                        string userFilePath = Path.Combine(StorageHelper.AllUsersStorageFolder, $"{found.Id}.json");
                        if (!File.Exists(userFilePath))
                        {
                            MessageBox.Show("User data file missing.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string userData = File.ReadAllText(userFilePath);
                        var user = JsonSerializer.Deserialize<User>(userData);
                        if (user.Password != password)
                        {
                            MessageBox.Show("Incorrect password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (user.Password == password && user.Role == Roles.user.ToString())
                        {
                            // Open Main Form
                            MainForm mainForm = new MainForm(user);
                            mainForm.Show();
                            this.Hide();
                        }
                        else if (user.Password == password && user.Role == Roles.casher.ToString())
                        {
                            CategoryManage casherform = new CategoryManage();
                            casherform.Show();
                            
                            // Hide Current Form TO avoid Errors ! 
                            this.Hide();
                        }
                    } else
                    {
                        MessageBox.Show("Email Not exist!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Button_SignUp_Click(object sender, EventArgs e)
        {
            // Open Sign Up Form Click Event
            // open user signup page when user click on this button
            RegisterFrom register = new RegisterFrom();
            register.Show();

            this.Hide();

        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Main Form Load Event
            // Load Defalut Folder With Their Function >....
            StorageHelper.CreateDefaultFolders();
        }

      

        public static string GetUserIdByEmail(string Email)
        {
            try
            {
                string EmailListPath = Path.Combine(StorageHelper.ProjectRoot, "Storage", "Users", "emails.json");
                if (!File.Exists(EmailListPath))
                {
                    return null;
                }

                string emailsData = File.ReadAllText(EmailListPath);

                var users = JsonSerializer.Deserialize<List<EmailMap>>(emailsData) ?? new List<EmailMap>();

                var user = users?.FirstOrDefault(u => string.Equals(u.Email, Email, StringComparison.OrdinalIgnoreCase));

                return user?.Id;
            }
            catch (Exception ex)
            {
                throw new Exception("Error Retrieving User ID: " + ex.Message);
            }

        }

    }


}
