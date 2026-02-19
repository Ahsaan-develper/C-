using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            //int pass;
            //do
            //{
            //    Console.WriteLine("Enter your password");
            //   pass = int.Parse(Console.ReadLine());
            //} while (pass != 1234);
            //Console.WriteLine("Login ! Welcome sir !!!");
            //question 12
            //Console.WriteLine("Enter your number");
            //int num = int.Parse(Console.ReadLine());
            //int fact = 1;
            //for(int i = 1; i <= num; i++)
            //{
            //    fact *=i ;
            //}
            //Console.WriteLine($"fact is {fact}");
            //question 13
            //Console.WriteLine("Enter your number");
            //int num = int.Parse(Console.ReadLine());
            //int sum = 0;
            //for (int i =1; i <= num; i++)
            //{
            //    sum += i;
            //}
            //Console.WriteLine($"The sum is : {sum}");
            //question 14
            //Console.WriteLine("Enter your number");
            //int num = int.Parse(Console.ReadLine());
            //int result,rem=0;
            //int org = num;
            //for (int i=0; i < num; i++)
            //{
            //result= num % 10;
            // rem=rem * 10 + result;
            //    num /= 10;
            //}
            //Console.WriteLine($" reverse number of {num} is : {rem}");
            //question 15
            int num;
            do
            {
                Console.WriteLine("1 . Check factorial");
                Console.WriteLine("2 . Check Even or odd");               
                Console.WriteLine("3 . Check Raisetopower");                
                Console.WriteLine("4 . Exit");                
                Console.WriteLine("Please enter your number");
                num = int.Parse(Console.ReadLine());
                Console.Clear();
                switch (num)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Enter your number ");
                        int num2 = int.Parse(Console.ReadLine());
                        int fact = 1;
                        for (int i = 1; i <= num2; i++)             
                        {
                            fact *= i;
                        }
                        Console.WriteLine($" factis : {fact}");
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("Enter First number ");
                        int n1 = int.Parse(Console.ReadLine());                       
                        if (n1 % 2 == 0)
                        {
                            Console.WriteLine("Number is even");
                        }
                        else
                        {
                            Console.WriteLine("Number is odd");
                        }
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("Enter base number ");
                        int bs = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter power number ");
                        int pow = int.Parse(Console.ReadLine());
                        int result = 1;
                        for (int i = 0; i < pow; i++)
                        {
                            result *= bs;
                        }
                        Console.Write($"{bs} raise to power {pow} is : {result}");
                        break;
                    default:
                        Console.WriteLine("Invalid number");
                        break;
                }
            } while (num != 4);
        }
    }
}
