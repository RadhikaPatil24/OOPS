using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Librar
{
    public class Room
    {
        // Fields
        private int id;
        private string type;
        private double price;
        private bool isBooked;

        // Properties
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public bool IsBooked
        {
            get { return isBooked; }
            private set { isBooked = value; } // Make set private so only class can change it
        }

        // Constructor
        public Room(int id, string type, double price)
        {
            id = id;
            type = type;
            price = price;
            isBooked = false;
        }

        // Methods
        public bool Book()
        {
            if (isBooked)
                return false;

            IsBooked = true; // Uses the property internally
            return true;
        }

        public void CancelBooking()
        {
            IsBooked = false;
        }
    }


}
