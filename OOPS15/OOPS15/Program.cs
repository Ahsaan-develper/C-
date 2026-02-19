using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS15
{
    class Program
    {
        static void Main(string[] args)
        {
            Complex c1 = new Complex(30, 40);
            Complex c2 = new Complex(20, 30);
            //Complex c3 = c1 + c2;
            //Complex c4 = c1 - c2;
            //Console.WriteLine(c3);
            //Console.WriteLine(c4);
            //if (c1  <c2)
            //{
            //    Console.WriteLine("C1 greater Than c2");
            //}
            //else
            //{
            //    Console.WriteLine("c2 greater than c1");
            //}
            //if (c1 == c2)
            //{
            //    Console.WriteLine("C1 == C2");
            //}
            //else
            //{
            //    Console.WriteLine("c1 not eqaul to c2");
            //}
            //if (c1 <= c2)
            //{
            //    Console.WriteLine("c1 <= c2");
            //}
            //else
            //{
            //    Console.WriteLine("c2 <=c1");
            //}
            //Complex c3 = c1 + 20;// 30 -20 = 10
            //Complex c4 = c1 - 20;// 30 + 20 = 50
            //Console.WriteLine(c3);
            //Console.WriteLine(c4);
            c1++;
            Console.WriteLine(c1);
        }
    }
}
