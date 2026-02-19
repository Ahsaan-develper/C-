using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class5
    {
        private static int bonus;
        public Class5(int newBonus)
        {
            bonus = newBonus;
        }
        public static int Bonus {
            get { return bonus;}
            set
            {
                bonus = value;
            }
        }
        public static int get()
        {
            return bonus;
        }
        public static void set(int b)
        {
            bonus = b;
        }
        public static void print()
        {
            Console.WriteLine($"The bonus is {bonus}");
        }

    }
}
