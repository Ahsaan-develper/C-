using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS11
{
    class Program
    {
        static void Main(string[] args)
        {
            GARDEN g = new GARDEN(100, 100);
            int area = g.calArea();
            g.calCost(area, 23);
        }
    }
}
