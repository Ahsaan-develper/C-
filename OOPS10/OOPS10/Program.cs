using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS10
{
    class Program
    {
        static void Main(string[] args)
        {
            CEO c = new CEO("Ahsan ali", "123", 10000);
            STAFF s = new STAFF("Ahsan ali", "123", 20000);
            MANAGER m = new MANAGER("Ahsaan Ali", "123", 40000);
            c.bonus();
            s.bonus();
            m.bonus();
            c.display();
            s.display();
            m.display();

        }
    }
}
