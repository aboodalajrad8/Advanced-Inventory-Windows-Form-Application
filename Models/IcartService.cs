using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{
    public interface  IcartService
    {
        void AddToCart(CartItem item);
        void RemoveFromCart(Guid productId);

        // void UpdateQuantity(Guid productId, int newQuantity);
        List<CartItem> GetCartItems();
        double GetTotalAmount();
        void ClearCart();
    }
}
