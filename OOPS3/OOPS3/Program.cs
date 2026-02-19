using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS3
{
    class Program
    {
        public static int avg(params int[] arr)
        {
            int sum = 0;
            if (arr.Length == 0)
            {
                return sum;
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    sum += arr[i];
                }
                 return( sum / arr.Length);
            }
        }
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter the base number");
            //int Base = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter the power of base");
            //int power = int.Parse(Console.ReadLine());
            //Practice R1 = new Practice(Base,power);
            //R1.result();
            // Practice p = new Practice("1127", "Ahsan Ali", 2.7f);
            //p.print();
            //Practice p1 = new Practice();
            //Practice p2 = new Practice("Ahsan ali");
            //Practice p3 = new Practice(27);
            //Practice p4 = new Practice("ahsan ali " , 17);
            //Console.WriteLine("Enter your age ");
            //int age = int.Parse(Console.ReadLine());
            //Practice a = new Practice();
            // a.show();
            //int result=avg(1, 2, 3, 4,5,6,7);
            //Console.WriteLine($"Sum : {result}");
            //int store = avg(1, 2, 3);
            //Console.WriteLine($"Sum : {store}");
            //Practice d = new Practice();
            //Practice d1 = new Practice("Ahsan", "bsse", 3.4);
            //  d.dispaly();
            //d1.dispaly();
            //Practice haris = new Practice();
            //haris.add(5000);
            //haris.print();
            //Console.WriteLine("Before hacking Haris balance");
            //haris.currentBalance = 10000;
            //haris.add( 30000);
            //haris.print();
        }
    }
}
