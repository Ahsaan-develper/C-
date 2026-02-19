using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Fraction
    {
        private int devided;
        private int deviser;
        public Fraction()
        {
            devided = 1;
            deviser = 1;         
        }
        public Fraction(int devided,int deviser)
        {
            this.devided = devided;
            this.deviser = deviser;
        }
        public void display()
        {
            Console.WriteLine($"The {devided}/{deviser}");
        }
    }
}
