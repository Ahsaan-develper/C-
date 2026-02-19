using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS7
{
    class Ractangle
    {
        private double length;
        private double width;
        public Ractangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public double area()
        {           
            return length * width;
            
        }
        public double perimeter()
        {
           return length+length +width+ width;
        }
        public bool square() {
            if (length == width)
            {
                return true;
                Console.WriteLine($"The ractangle is square");
            }
            else
            {
                return false;
                Console.WriteLine($"The ractangle is not square");
            }
        }
    }
}
