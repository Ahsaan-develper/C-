using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS8
{
    class BANKACCOUNT
    {
        private string name;
        private int id;
        private static double bonus = 0.05;
        public static int nextid { get; set; }
        private double balance;

        //public BANKACCOUNT(string name ,double  balance)
        //{
        //    this.name = name;     
        //    this.id = nextid;
        //    nextid++;
        //this.balance = balance+ (balance * bonus);
        // }
        public BANKACCOUNT(double newBonus)
        {
            bonus = newBonus;
        }
        public static double bonusrate{
            get { return bonus; }
            set { bonus = value; }
            }
        //public static double get(double newrate)
        //{
        //    return bonus;
        //}
        //public static void set (double b)
        //{
        //    bonus = b;
        //}
        public void print()
        {
       //     Console.WriteLine($"The name : {name}");
         //   Console.WriteLine($"The id : {id}");
         //   Console.WriteLine($"The balance after bonus: {balance}");
        }
    }
}
