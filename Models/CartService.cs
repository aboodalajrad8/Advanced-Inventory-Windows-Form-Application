using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{
    public class CartService : IcartService
    {
        private List<CartItem> _cart = new List<CartItem>();

        public void AddToCart(CartItem item)
        {
            _cart.Add(item);
        }

        public void RemoveFromCart(Guid productId)
        {
            var item = _cart.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                _cart.Remove(item);
            }
        }

        public List<CartItem> GetCartItems()
        {
            return _cart;
        }
        public double GetTotalAmount()
        {
            return _cart.Sum(item => item.TotalPrice);
        }
        public void ClearCart()
        {
            _cart.Clear();
        }
    }
}
