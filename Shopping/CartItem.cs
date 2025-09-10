using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping
{
    internal class CartItem
    {
        // Fields
        private Product _product;
        private int _quantity;

        // Properties
        public Product Product
        {
            get { return _product; }
        }

        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        // Constructor
        public CartItem(Product product, int quantity)
        {
            _product = product;
            _quantity = quantity;
        }

        // Method
        public decimal GetTotal()
        {
            return _product.Price * _quantity;
        }
    }
}
