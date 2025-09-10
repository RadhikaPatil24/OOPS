using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike
{
    internal class CarRide: Ride
    {
        private int farePerKm = 12;
        public override double Charge(double KM)
        {
            if (KM > 0)
            {
                return farePerKm * KM;
            }
            else
            {
                Console.WriteLine($"Invalid kilometer value: {KM}. Please enter a positive number.");
                return 0; 
            }
        }
    }
}
