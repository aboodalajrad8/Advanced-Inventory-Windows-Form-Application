using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace Advanced_InventoryApp.Models
{
    public class InvoiceService : IInvoiceService
    {
        private string _invoicesPath = StorageHelper.AllInvoicesFile;
        public Invoice CreateInvoice(Guid userId , List<CartItem> items)
        {
            return new Invoice
            {
                InvoiceId = Guid.NewGuid(),
                UserId = userId,
                Date = DateTime.Now,
                Items = items
            };
        }
        public void SaveInvoice(Invoice invoice)
        {
            List<Invoice> invoices = new List<Invoice>();
            // Load existing invoices if the file exists
            if (File.Exists(_invoicesPath))
            {
                string existingData = File.ReadAllText(_invoicesPath);
                if (!string.IsNullOrWhiteSpace(existingData))
                {
                    invoices = JsonSerializer.Deserialize<List<Invoice>>(existingData) ?? new List<Invoice>();
                }
            }
            // Add the new invoice
            invoices.Add(invoice);
            // Save back to the file
            string jsonData = JsonSerializer.Serialize(invoices, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_invoicesPath, jsonData);
        }

        public string GenerateeReport(Invoice invoice)
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine($"Invoice ID: {invoice.InvoiceId}");
            report.AppendLine($"User ID: {invoice.UserId}");
            report.AppendLine($"Date: {invoice.Date}");
            report.AppendLine("Items:");
            foreach (var item in invoice.Items)
            {
                report.AppendLine($" - {item.Name}: {item.Quantity} x {item.Price} = {item.TotalPrice}");
            }
            report.AppendLine($"Total Amount: {invoice.totalAmount}");
            return report.ToString();
        }

        public List<Invoice> GetInvoicesByUserId(Guid userid)
        {
            if (!File.Exists(_invoicesPath))
            {
                return new List<Invoice>();
            }
            string jsonData = File.ReadAllText(_invoicesPath);
            List<Invoice> invoices = JsonSerializer.Deserialize<List<Invoice>>(jsonData) ?? new List<Invoice>();

            return invoices.Where(i => i.UserId == userid).ToList();
        }
    }
}
