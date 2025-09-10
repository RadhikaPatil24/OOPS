using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping
{
    internal class ShoppingCart
    {
        private List<CartItem> _cartItems;

        // Property
        public List<CartItem> CartItems
        {
            get { return _cartItems; }
        }

        // Constructor
        public ShoppingCart()
        {
            _cartItems = new List<CartItem>();
        }

        public void AddItem(Product product, int quantity)
        {
            CartItem found = null;
            foreach (CartItem item in _cartItems)
            {
                if (item.Product.Id == product.Id)
                {
                    found = item;
                    break;
                }
            }

            if (found != null)
            {
                found.Quantity += quantity;
            }
            else
            {
                _cartItems.Add(new CartItem(product, quantity));
            }
        }

        public void RemoveItem(int productId)
        {
            for (int i = 0; i < _cartItems.Count; i++)
            {
                if (_cartItems[i].Product.Id == productId)
                {
                    _cartItems.RemoveAt(i);
                    break;
                }
            }
        }

        public void UpdateItem(int productId, int newQuantity)
        {
            foreach (CartItem item in _cartItems)
            {
                if (item.Product.Id == productId)
                {
                    item.Quantity = newQuantity;
                    break;
                }
            }
        }

        public decimal GetSubtotal()
        {
            decimal subtotal = 0;
            foreach (CartItem item in _cartItems)
            {
                subtotal += item.GetTotal();
            }
            return subtotal;
        }

        public decimal GetTotalWithTax()
        {
            decimal subtotal = GetSubtotal();
            decimal tax = subtotal * 0.05m;
            return subtotal + tax;
        }

        public void DisplayCart()
        {
            Console.WriteLine("\nCart Items:");
            foreach (CartItem item in _cartItems)
            {
                Console.WriteLine($"{item.Product.Name} ₹{item.Product.Price} × {item.Quantity} = ₹{item.GetTotal()}");
            }

            Console.WriteLine($"\nSubtotal: ₹{GetSubtotal()}");
            Console.WriteLine($"Total with 5% tax: ₹{GetTotalWithTax()}");
        }
    }
}
