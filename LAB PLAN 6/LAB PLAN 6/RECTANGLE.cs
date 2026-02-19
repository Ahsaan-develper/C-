using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_6
{
    public class RECTANGLE : SHAPE
    {
        private double lenght;
        private double width;
        public RECTANGLE(double lenght, double width)
        {
            this.lenght = lenght;
            this.width = width;
        }
        public void calArea()
        {
            Console.WriteLine($"length * width : {lenght * width}");
        }
    }
}