using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS6
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student("Ahsaan Ali",3.2);
            s.print();
            Student s1 = new Student("Ahsaan Ali",6.1);
            s1.print();
        }
    }
}
