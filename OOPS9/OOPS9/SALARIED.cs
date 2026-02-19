using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS9
{
    class SALARIED:Employee
    {
        private int salary;
        public SALARIED(int salary, string name,double taxrate) : base(name,taxrate)
        {
            this.salary = salary;
        }
        public override double calSalary()
        {
            return salary * taxRate;
        }
    }
}
