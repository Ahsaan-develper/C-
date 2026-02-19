using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Quadratic
    {
        private double a;
        private double  b;
        private double c;
        private double root1;
        private double root2;
        private bool realRoot = false;
        public Quadratic()
        {

        }
        public void input()
        {
            Console.WriteLine("Enter your a ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter your b ");
            b = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter your c ");
            c = double.Parse(Console.ReadLine());
        }
       
        public void calculate()
        {
            
            double dec = (b * b) - (4 * a * c);
            if(dec >= 0)
            {
                root1 = (-b + Math.Sqrt(dec)) / (2 * a);
                root2 = (-b - Math.Sqrt(dec)) / (2 * a);
                realRoot = true;
            }
            else
            {
                realRoot = false;
            }        
        }
        public bool check()
        {
            return realRoot;
        }
        public void display()
        {
            if (check())
            {
                Console.WriteLine($"The roots are real {root1} : {root2} ");
            }
            else
            {
                Console.WriteLine("Roots are imaginary");
            }
        }
    }
}
