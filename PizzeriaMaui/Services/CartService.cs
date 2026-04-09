using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaMaui.Models;
using System.Collections.ObjectModel;

namespace PizzeriaMaui.Services
{
    public class CartService
    {
        public ObservableCollection<CartItem> Items { get; private set; } = new();

        public void AddToCart(CartItem item)
        {
            Items.Add(item);
        }

        public void RemoveFromCart(CartItem item)
        {
            Items.Remove(item);
        }

        public void ClearCart()
        {
            Items.Clear();
        }

        public decimal GetTotalAmount() => Items.Sum(i => i.TotalPrice);
        public int GetTotalQuantity() => Items.Sum(i => i.Quantity);
    }
}
