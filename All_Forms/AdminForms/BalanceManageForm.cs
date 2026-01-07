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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    public partial class BalanceManageForm : Form
    {
        public BalanceManageForm()
        {
            InitializeComponent();
        }

        private void Button_SearchUser_Click(object sender, EventArgs e)
        {

            string UserEmail = TextBox_UserEmail.Text;
            if (UserEmail != null)
            {
                string text = File.ReadAllText(StorageHelper.AllUsersOneJsonFilePath);
                List<EmailMap> em = JsonSerializer.Deserialize<List<EmailMap>>(text);
                var found = em.FirstOrDefault(m => string.Equals(m.Email, UserEmail , StringComparison.OrdinalIgnoreCase));
                if (found != null) 
                {
                    TextBox_Id.Text = found.Id;
                    User ChosenUser = User.LoadUserInfo(found.Id);
                    TextBox_Balance.Text = ChosenUser.Balance.ToString();
                }
            }
        }

        private void Button_AddBalance_Click(object sender, EventArgs e)
        {
            string balance = TextBox_AddBalance.Text;
            if (null != balance)
            {
                if (double.Parse(balance) > 0)
                {
                    User ChosenUser = User.LoadUserInfo(TextBox_Id.Text);
                    ChosenUser.AddBalance(ChosenUser, double.Parse(TextBox_Balance.Text));
                    MessageBox.Show("Balance Added Sucsesfully ! ", "Addind Balance", MessageBoxButtons.OK);
                    balance = null;
                    return;
                }
                else
                {
                    MessageBox.Show("You Should Enter Balance more thsn 0 !", "Addind Balance Erroe", MessageBoxButtons.OK);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Get User  Info First !" , "Adding Balance Error !" , MessageBoxButtons.OK);
                return;
            }
        }
    }
}
