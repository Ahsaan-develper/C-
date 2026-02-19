using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS10
{
    class CEO:PERSON
    {
        public CEO(string name ,string id ,int salary):base(name ,id,salary)
        {

        }
        public override float bonus()
        {
            return allowance = 20 * salary / 100;
        }
        public new void display()
        {
            base.display();
        }
    }
}
