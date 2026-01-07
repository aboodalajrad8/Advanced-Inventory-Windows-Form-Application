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
using System.IO;
using Advanced_InventoryApp.All_Forms.UserForms;

namespace Advanced_InventoryApp
{
    public partial class MainForm : Form
    {
        private User _CurrentUser;
        private string _UserCurrentLanguage;
        public MainForm(User user)
        {
            InitializeComponent();
            _CurrentUser = user;
            _UserCurrentLanguage = user.Language;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ChangeLanguage();
        }

        private void Button_Buy_Click(object sender, EventArgs e)
        {
            BuyForm mf = new BuyForm(_CurrentUser);
            mf.Show();

            this.Hide();
        }

        private void Button_LogOut_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.Show();

            this.Hide();
        }

        public void ChangeLanguage()
        {
            Label_Welcome.Text = Translation.GetText(_UserCurrentLanguage , "Main_Form", "Welcome").Replace("#UserName", _CurrentUser.Name);
            Label_Email.Text = Translation.GetText(_UserCurrentLanguage, "Main_Form", "Email").Replace("#Email", _CurrentUser.Email);
            Label_Balance.Text = Translation.GetText(_UserCurrentLanguage, "Main_Form", "Balance").Replace("#Balance", _CurrentUser.Balance.ToString());

            Button_Buy.Text = Translation.GetText(_UserCurrentLanguage, "Main_Form", "ShowCategoriesButton");
            Button_LogOut.Text = Translation.GetText(_UserCurrentLanguage, "Main_Form", "LogOutButton");
        }

        private void Button_ChangeLanuage_Click(object sender, EventArgs e)
        {
            if (_UserCurrentLanguage == "ar")
            {
                _UserCurrentLanguage = "en";
            }
            else
            {
                _UserCurrentLanguage = "ar";
            }
            ChangeLanguage();
        }
    }
}
