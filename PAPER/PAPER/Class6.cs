using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class6
    {
        private static int bonus;
        public Class6()
        {
            bonus = 3;
        }
        public static int Bonus
        {
            get { return bonus; }
            set
            {
                bonus = value;
            }
        }
        public static void print()
        {
            Console.WriteLine($"The bonus is {bonus}");
        }
    }
}
