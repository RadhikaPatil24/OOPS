using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Airline
{
    public class Flight
    {
        // Fields
        private string source;
        private string destination;
        private int cost;

        // Properties
        public string Source
        {
            get { return source; }
            set { source = value; }
        }

        public string Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public int Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        // Constructor
        public Flight(string source, string destination, int cost)
        {
            this.source = source;
            this.destination = destination;
            this.cost = cost;
        }
    }

}
