using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Advanced_InventoryApp
{
    public partial class RegisterFrom : Form
    {
        public RegisterFrom()
        {
            InitializeComponent();
        }

        private void Button_Register_Click(object sender, EventArgs e)
        {
            try
            {
                // Get RegisterFrom user input values
                string name = TextBox_Name.Text;
                string email = TextBox_Email.Text;
                string password = TextBox_Password.Text;
                string confirmPassword = TextBox_CondirmPassword.Text;

                bool Valid = true;
                // Validate user input
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
                {
                    Valid = false;
                    MessageBox.Show("Sorry , Enter your data correctly ! ", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (password != confirmPassword)
                {
                    MessageBox.Show("Password and Confirm Password do not match.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!Validator.IsStrongPassword(password))
                {
                    MessageBox.Show("The password should has a uppercase , lowercase , special charatier and has digit" , "Password Not Strong Enough" );
                    return;
                }
                // true and true = true 
                // true and false = false ! 
                Valid = Validator.IsValidEmail(email) && Validator.IsStrongPassword(password) /* && Validator.IsValidName(name) */;
                if (!Valid)
                {
                    MessageBox.Show("Sorry , Data not valid ! ", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //throw new DataNotValidException("Sorry , Data not valid !");
                }
                // If validation passes, proceed with registration logic (e.g., save to local storage as json .....)
                // register new user logic goes here
                User user = new User(name, email, password);
                user.SaveUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error While Registeration ! " + ex.Message , "Error Regestertaion");
                return;
            }
        }

        private void Button_Login_Click(object sender, EventArgs e)
        {
            // Login Button Return The User To Login Form
            Login login = new Login();
            login.Show();

            // Hide current form (registerform) to esacpe user input errors on multiple forms
            this.Hide();
        }

        private void Button_ShowPassword_Click(object sender, EventArgs e)
        {
            // Disable Password Char To Show Password And Confirm Password and Enable It Back To Hide Passwords

            // Check if passwordChar set to * first to decide whether to show or hide password
            if (TextBox_Password.PasswordChar == '*')
            {
                // the char '\0' means no char, so the password will be shown as normal text
                TextBox_Password.PasswordChar = '\0';
                TextBox_CondirmPassword.PasswordChar = '\0';
            }
            else 
            {
                // set password char back to * to hide passwords
                TextBox_Password.PasswordChar = '*';
                TextBox_CondirmPassword.PasswordChar = '*';
            }
        }
    }
}
