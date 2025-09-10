using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    public class Guest
    {
        private int guestId;
        private string name;

        public int GuestId
        {
            get { return guestId; }
            set { guestId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Guest(int guestId, string name)
        {
            this.guestId = guestId;
            this.name = name;
        }
    }

}
