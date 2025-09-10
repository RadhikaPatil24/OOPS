using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping
{
    internal class Product
    {
        private int _id;
        private string _name;
        private decimal _price;

        // Properties
        public int Id
        {
            get { return _id; }
        }

        public string Name
        {
            get { return _name; }
        }

        public decimal Price
        {
            get { return _price; }
        }

        // Constructor
        public Product(int id, string name, decimal price)
        {
            _id = id;
            _name = name;
            _price = price;
        }
    
    }
}
