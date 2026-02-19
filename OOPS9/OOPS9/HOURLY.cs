using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS9
{
    class HOURLY:Employee
    {
        private int hours;
        private int rate;
        public HOURLY(int hours,int rate,string name ,double taxrate):base(name,taxrate)
        {
            this.hours = hours;
            this.rate = rate;
        }
        public override double calSalary()
        {
            return (hours * rate) * taxRate;
        }
    }
}
