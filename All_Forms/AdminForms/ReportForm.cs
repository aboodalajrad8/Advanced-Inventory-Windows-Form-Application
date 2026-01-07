using Advanced_InventoryApp.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json.Serialization;


namespace Advanced_InventoryApp.All_Forms.AdminForms
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            List<Invoice> invoices = GetAllInvoices();

            if (invoices.Count == 0)
            {
                MessageBox.Show("No sales found in the system.");
                return;
            }

            // بناء التقرير باستخدام StringBuilder
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Application Sales Report (Admin) ===");
            sb.AppendLine($"Total Invoices: {invoices.Count}");
            sb.AppendLine("----------------------------");

            double grandTotal = 0;

            foreach (var invoice in invoices)
            {
                sb.AppendLine($"Invoice ID: {invoice.InvoiceId}");
                sb.AppendLine($"User ID: {invoice.UserId}");
                sb.AppendLine($"Date: {invoice.Date}");
                sb.AppendLine("Items:");

                foreach (var item in invoice.Items)
                {
                    sb.AppendLine($"- {item.Name} | Qty: {item.Quantity} | Unit Price: {item.Price} | Total: {item.TotalPrice}");
                }

                sb.AppendLine($"Invoice Total: {invoice.totalAmount}");
                sb.AppendLine("----------------------------");

                grandTotal += invoice.totalAmount;
            }

            sb.AppendLine($"Grand Total of All Sales: {grandTotal}");

            // عرض التقرير في RichTextBox
            RichTextBox_AllReport.Text = sb.ToString();
        }

        private  List<Invoice> GetAllInvoices ()
        {
            try
            {
                string path = StorageHelper.AllInvoicesFile;
                string text = File.ReadAllText(path);

                if (!File.Exists(path))
                {
                    throw new Exception("All Invoices File not Found in storage folder");
                }

                return JsonSerializer.Deserialize<List<Invoice>>(text) ?? new List<Invoice>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting all invoices ! " + ex.Message);
                return new List<Invoice>();
            }
        }

        private void Button_BackHome_Click(object sender, EventArgs e)
        {
            AdminForm af = new AdminForm();
            af.Show();
            this.Hide();
        }
    }
}
