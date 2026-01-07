using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{
    public class Invoice
    {
        public Guid InvoiceId { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public List<CartItem> Items { get; set; }

        public double totalAmount
        {
            get
            {
                return Items != null ? Items.Sum(item => item.TotalPrice) : 0;
            }
        }
    }

}
