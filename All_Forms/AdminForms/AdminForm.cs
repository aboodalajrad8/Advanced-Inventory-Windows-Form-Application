using Advanced_InventoryApp.All_Forms.AdminForms;
using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Advanced_InventoryApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void Button_AddEmployee_Click(object sender, EventArgs e)
        {
            string EmailsFilePath = StorageHelper.AllUsersOneJsonFilePath;
            string usersEmailsList = System.IO.File.ReadAllText(EmailsFilePath);
            List<EmailMap> emails = JsonSerializer.Deserialize<List<EmailMap>>(usersEmailsList) ?? new List<EmailMap>();

            string Email = TextBox_Email.Text;
            var exist = emails.FirstOrDefault(i => string.Equals(i.Email, Email, StringComparison.OrdinalIgnoreCase));

            if (exist != null)
            {
                User user = User.LoadUserInfo(exist.Id);
                if (user.Role == Roles.casher.ToString())
                {
                    MessageBox.Show("This Employee Already Exists !" , "Adding Exists Employee !");
                    Label_info.Text = "This Employee Already Exists !";
                    return;
                }
                else
                {
                    User.ChangeUserRole(user, Roles.casher.ToString());
                    MessageBox.Show("User Role Changed To Employee Successfully !");
                    Label_info.Text = "User Role Changed To Employee Successfully !";
                    return;
                }
            }
            else
            {
                string username = TextBox_UserName.Text ?? null;
                string password = TextBox_Password.Text ?? null;
                if (username.IsValidName() && password.IsStrongPassword() && username != null && password != null) 
                { 
                    User newEmployee = new User(username, Email, password);
                    User.ChangeUserRole(newEmployee, Roles.casher.ToString());
                    newEmployee.SaveUser();
                    MessageBox.Show("Employee Added Successfully !" , "Adding Employee !");
                    Label_info.Text = "Employee Added Successfully !";
                }
                else
                {
                    MessageBox.Show("Invalid UserName Or Weak Password !" , "Adding New Employee !");
                    Label_info.Text = "Invalid UserName Or Weak Password !";
                }
            }
            
        }

        private void Button_DeleteEmployeeFormLoad_Click(object sender, EventArgs e)
        {
            string EmailsFilePath = StorageHelper.AllUsersOneJsonFilePath;
            string usersEmailsList = System.IO.File.ReadAllText(EmailsFilePath);
            List<EmailMap> emails = JsonSerializer.Deserialize<List<EmailMap>>(usersEmailsList) ?? new List<EmailMap>();

            string Email = TextBox_Email.Text;
            var exist = emails.FirstOrDefault(i => string.Equals(i.Email, Email, StringComparison.OrdinalIgnoreCase));
            if (exist != null)
            {
                User user = User.LoadUserInfo(exist.Id);
                if (user != null) 
                {
                    if (user.Role == Roles.casher.ToString())
                    {
                        User.ChangeUserRole(user , Roles.user.ToString());
                        MessageBox.Show("Employee Role Changed to user Successfully !" , "Deleting Employee !");
                        Label_info.Text = "Employee Role Changed To user successfully !";
                    }
                    else
                    {
                        MessageBox.Show("This User Is Not An Employee !" , "Deleting Employee !");
                        Label_info.Text = "This User Is Not An Employee !";
                    }
                }
                else
                {
                    MessageBox.Show("User Not Found !" , "Deleting Employee !");
                    Label_info.Text = "User Not Found !";
                }
            }

        }

        private void Button_Manage_Categories_Click(object sender, EventArgs e)
        {
            CategoryManage cm = new CategoryManage();
            cm.Show();

            this.Hide();
        }

        private void Button_SalesReports_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            rf.Show();
            this.Hide();
        }
    }
}
