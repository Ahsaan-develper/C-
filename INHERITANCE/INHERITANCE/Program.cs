using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INHERITANCE
{
    class Program
    {
        static void Main(string[] args)
        {
            FACULTY waqar = new FACULTY();
            waqar.setData(101,"Waqar ",100000,"Assistant professor");
            waqar.print();
        }
    }
}
