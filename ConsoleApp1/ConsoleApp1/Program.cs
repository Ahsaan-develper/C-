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
            //Console.WriteLine("Enter your name");
            //string name= Console.ReadLine();

            //Console.WriteLine("Enter your age");
            //int age =int.Parse(Console.ReadLine()) ;

            //Console.WriteLine("Enter your height");
            //double height = double.Parse(Console.ReadLine());

            //Console.WriteLine($"name is {name} \n age is {age} \n height is {height}");
            //Question 2 
            //Console.WriteLine("Enter first number");
            //int num = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter second number");
            //int num1 = int.Parse(Console.ReadLine());

            //Console.WriteLine($"num + num1 = {num + num1} \n num - num1 = {num - num1} \n num / num1 = {num / num1} \n num * num1 = {num * num1}");
            //question 3 
            //Console.WriteLine("Enter your name");
            //string name = Console.ReadLine();

            //Console.WriteLine("Enter your age");
            //int age = int.Parse(Console.ReadLine());

            //Console.WriteLine($"Hello {name} Your age is {age}");
            //question 4
            //question 5
            //Console.WriteLine("Enter your age");
            //int age = int.Parse(Console.ReadLine());

            //if (age >= 18)
            //{
            //    Console.WriteLine("Welcome to cricket club");
            //}
            //else
            //{
            //    Console.WriteLine("You are  to young to play in club");
            //}
            //question 6
            //Console.WriteLine("Enter num1 ");
            //int num1= int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter num2 ");
            //int num2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter operator (+,-,/,*) ");
            //char op = char.Parse(Console.ReadLine());
            //switch (op) {
            //   case '-':
            //        {
            //            Console.WriteLine($"num1 - num2 = {num1 - num2}");
            //            break;
            //        }
            //    case '+':
            //        {
            //            Console.WriteLine($"num1 + num2 = {num1 + num2}");
            //            break;
            //        }
            //    case '/':
            //        {
            //            Console.WriteLine($"num1 / num2 = {num1 / num2}");
            //            break;
            //        }
            //    case '*':
            //        {
            //            Console.WriteLine($"num1 * num2 = {num1 * num2}");
            //            break;
            //        }
            //question 7
            //Console.WriteLine("Enter num1 ");
            //int num1 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter num2 ");
            //int num2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter num3 ");
            //int num3 = int.Parse(Console.ReadLine());

            //if (num1 > num2 && num1 > num3)
            //{
            //    Console.WriteLine("num1 greater than num 2 and num 3");
            //}
            //else if (num2 > num1 && num2 > num3)
            //    Console.WriteLine("num2 greater than num 1 and num 3");
            //else
            //{
            //    Console.WriteLine("num3 greater than num 1 and num 2");
            //}
            //question 8
            //Console.WriteLine("Enter three digit number ");
            //int num1 = int.Parse(Console.ReadLine());
            //int num2 = 321;
            //if(num1 == num2)
            //{
            //    Console.WriteLine("same ");
            //}
            //else
            //{
            //    Console.WriteLine(" Not same ");
            //}
            //question 9
            //Console.WriteLine("Enter number");
            //int num = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine(i);
            //}
            //question 10
            //console.writeline("enter table number");
            //int table = int.parse(console.readline());
            //for (int i = 1; i <= 10; i++)
            //{
            //    console.writeline($"{table } x {i} = {table * i}");
            //}
            //question14
            Console.WriteLine("Enter your number ");
            int num = int.Parse(Console.ReadLine());
            int result, rem = 0;
            while (num > 0)
            {
               result = num % 10;
                rem = rem * 10 + result;
                num /= 10;
            }
            Console.WriteLine("Your reverse number is as : ",result);
    }
    }
}
