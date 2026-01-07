using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{
    public interface IInvoiceService
    {
        Invoice CreateInvoice(Guid UserId , List<CartItem> items);

        void SaveInvoice(Invoice invoice);

        string GenerateeReport(Invoice invoice);

        List<Invoice> GetInvoicesByUserId(Guid UserId);

    }
}
