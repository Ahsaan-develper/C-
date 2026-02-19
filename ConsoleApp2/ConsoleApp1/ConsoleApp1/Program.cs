using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter your number ");
            //int num = int.Parse(Console.ReadLine());
            //int rem = 0;
            //while (num > 0)
            //{
            //    int result = num % 10; 
            //    rem = rem * 10 + result;
            //    num /= 10;
            //}
            //Console.WriteLine($"Your reverse number is as : {rem} ");
            //question 
            //Console.WriteLine("Enter your numbers");
            //int num = int.Parse(Console.ReadLine());
            //int sum = 0;
            //while (num > 0)
            //{
            //    int digit = num % 10;
            //    sum += digit;
            //    num /= 10;
            //}
            //Console.WriteLine($" the sum is { sum}");
            //question 
            Console.WriteLine("Enter the number ");
            int num = int.Parse(Console.ReadLine());
            int count = 0;
            while (num > 0)
            {
                int digit = num % 10;
                count++;
                num /= 10;
            }
            Console.WriteLine($"Counts : {count}");
        }
    }
}
