using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS8
{
   static class TIME
    {
        public static void prntTime()
        {
            Console.WriteLine($"Current time {DateTime.Now.ToShortTimeString()}");
        }
        public static void printDate()
        {
            Console.WriteLine($"Current Date {DateTime.Now.ToShortDateString()}");
        }
    }
}
