using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS9
{
    class COMISSION:Employee
    {
        private double comi;
        public COMISSION(double comi,string name,double taxrate ):base(name,taxrate)
        {
            this.comi = comi;
        }
        public override double calSalary()
        {
            return comi * taxRate;
        }
    }
}
