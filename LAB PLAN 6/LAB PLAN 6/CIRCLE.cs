using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_6
{
    public class CIRCLE : SHAPE
    {
        private double r;
        public CIRCLE(double r)
        {
            this.r = r;
        }
        public void calArea()
        {
           
            Console.WriteLine($" The area of circle : { 3.14 * (r*r)}");
        }
    }
}