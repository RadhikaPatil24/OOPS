using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    public class Room
    {
        private int roomId;
        private string type;
        private double price;
        private bool isBooked;

        public int RoomId
        {
            get { return roomId; }
            set { roomId = value; }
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
            private set { isBooked = value; }
        }

        public Room(int id, string type, double rate)
        {
            roomId = id;
            this.type = type;
            price = rate;
            isBooked = false;
        }

        public bool Book()
        {
            if (isBooked)
                return false;

            IsBooked = true;
            return true;
        }

        public void CancelBooking()
        {
            IsBooked = false;
        }
    }

}
