using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Rectangle
    {
        private double width;
        private double height;
        public Rectangle(double width,double height)
        {
            this.width = width;
            this.height = height;
        }
        public void area()
        {
            Console.WriteLine($"The area : {width * height}");
        }
        public void perimeter()
        {
            Console.WriteLine($"The perimeter : {2 *(height+ width)}");
        }

    }
}
