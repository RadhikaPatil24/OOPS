using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payrol
{
    internal class ContractEmployee:Employee
    {
        public Double HourlyPay { get; }
        public int HoursWorked { get; }
        public ContractEmployee(int id,string name,Double Hourpay,int workhours):base(id,name)
        {
            HourlyPay = Hourpay;
            HoursWorked = workhours;
        }
        public override Double calculateSalary()
        {
            return HourlyPay*HoursWorked;
        }
    }
}
