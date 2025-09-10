using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payrol
{
    abstract class Employee
    {
        public int  empId{ get; }
        public string empName { get; }

        public Employee(int id, string name)
        {
            empId = id;
            empName = name;
        }
     public abstract Double calculateSalary();
      
    }
}
