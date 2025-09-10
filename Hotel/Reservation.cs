using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Hotel
{
    public class Reservation
    {
        private Guest guest;
        private Room room;

        public Guest Guest
        {
            get { return guest; }
            set { guest = value; }
        }

        public Room Room
        {
            get { return room; }
            set { room = value; }
        }

        public Reservation(Guest guest, Room room)
        {
            this.guest = guest;
            this.room = room;
        }
    }

}
