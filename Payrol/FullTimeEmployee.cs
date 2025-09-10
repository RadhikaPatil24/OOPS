using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payrol
{
    internal class FullTimeEmployee:Employee
    {
        public Double MonthlySalary { get; }
        public FullTimeEmployee(int id,string name,Double MonthlySalary):base(id,name)
        {
            this.MonthlySalary = MonthlySalary;
        }
        public  override Double calculateSalary()
        {
            return  MonthlySalary;
        }
    }
}
