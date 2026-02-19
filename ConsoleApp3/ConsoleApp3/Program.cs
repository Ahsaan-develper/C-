using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Program
    {
        public static int square(int num)
        {
            return num * num;
        }
        public static void tabledraw(int table, int limit)
        {
            for (int i = 0; i < limit; i++)
            {
                Console.WriteLine($"{table} x {i} = {table * i}");
            }
        }
        public static void swap(ref int first, ref int second)
        {
            int temp = first;
            first = second;
            second = temp;
        }
        public static void add(int a, int b)
        {
            int sum = 0;
            sum = a + b;
            Console.WriteLine($"a+b : {a + b}");
        }
        public static void add(int a, int b, int c)
        {
            int sum = 0;
            sum = a + b + c;
            Console.WriteLine($"a+b : {a + b + c}");
        }
        public static void add(int a, int b, int c, int d)
        {
            int sum = 0;
            sum = a + b + c + d;
            Console.WriteLine($"a+b : {a + b + c + d}");
        }
        public static void power()
        {
            Console.WriteLine("Enter your base ");
            int Base = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter your power ");
            int power = int.Parse(Console.ReadLine());
            int store = 1;
            for (int i = 0; i < power; i++)
            {
                store *= Base;
            }
            Console.WriteLine($"Your result is : {store}");
        }
        public static void arra(params string[] name)
        {
            for (int i = 0; i < name.Length; i++)
            {
                Console.WriteLine(name[i]);
            }

        }
        public static void array(params int[] numbers)
        {
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine($"Sum is : {sum}");
        }
        public static void print(params int[] number)
        {
            for (int i = 0; i < number.Length; i++)
            {
                Console.WriteLine(number[i]);
            }
        }
        public static void inputData(int[] array)
            {
          
            for (int i=0; i<array.Length; i++)
            {
                Console.Write($"Enter next");
                array[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine();
            }
        public static void Print(int[] array)
        {
           foreach(int data in array)
            {
                Console.Write($"{data} \t");
            }
            Console.WriteLine();
        }
        public static string[] bestbuddy()
        {
            string[] arr = { "Ahsaan", "Ali", "Habib" };
            return arr;
        }
        public static void jagg()
        {
            int[][] jagged = new int[3][];
            jagged[0] = new int[3];
            jagged[1] = new int[5];
            jagged[2] = new int[2];
            for (int i=0; i<3; i++)
            {
                Console.Write("Enter elements of 1st row");
                jagged[0][i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Enter elements of 2st row");
                jagged[1][i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < 2; i++)
            {
                Console.Write("Enter elements of 3st row");
                jagged[2][i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{jagged[0][i]}");
            }
            Console.WriteLine();
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"{jagged[1][i]}");
            }
            Console.WriteLine();
            for (int i = 0; i < 2; i++)
            {
                Console.Write($"{jagged[2][i]}");
            }
            Console.WriteLine();
        }
        public static string Degree(ref string degree)
        {
            string program = "";
            string msg = "Invalid degree so defualt degtree will be set !!! ";
            if (degree == "BSSE" || degree == "BSCS" || degree == "BSAI")
            {
                program = degree;
            }
            else
            {
                program = "BSSE";
                Console.WriteLine(msg);
            }
            return program;
        }
        public static void getInfo(ref string name , ref string degree ,ref string[] sports)
        {
            Console.WriteLine("DCS sports 2025 ");
            Console.WriteLine("----------------- ");
            Console.WriteLine("Enter your name");
            name = Console.ReadLine();
            Console.WriteLine("Enter your degree program");
            degree = Console.ReadLine().ToUpper();
            for (int i=0; i < sports.Length; i++)
            {
                Console.WriteLine($"Enter your fav sports {i + 1}");
                sports[i] = Console.ReadLine();
            }
        }
        public static void printInfo(string name , string degree, string[] sports)
        {
            Console.WriteLine("DCS sports 2025");
            Console.WriteLine("---------------");
            Console.WriteLine($"Name :{name}");
            degree = Degree(ref degree);
            Console.WriteLine($"Degree : {degree}");
            Console.WriteLine("Participating in sports");
            for (int i = 0; i < sports.Length; i++)
            {
                Console.WriteLine($"{i+1}.{sports[i]}");
            }
        }
        public static void inputInfo(string[,] mark)
        {
            int rows = mark.GetLength(0);
            int col  = mark.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (j == 0)
                    {
                        Console.Write("Enter studets name: \t\t");
                        mark[i,j]= Console.ReadLine();
                    }
                    else
                    {
                        Console.Write($"Enter marks of{j} course");
                        mark[i,j] = Console.ReadLine();

                      }
                    }
                }
            }
        public static void print(string[,] marks)
        {
            int row = marks.GetLength(0);
            int col = marks.GetLength(1);
            float sum = 0;
            float[] percent = new float[row];
            for (int i = 0; i < row; i++)
            {
                for (int j = 1; j < col; j++)
                {
                    sum += int.Parse(marks[i, j]);
                    percent[i] = sum / 200 * 100;
                }
                sum = 0;
            }
            Console.WriteLine($"\nNAME\tOOP\tDBS\t%Age");
            Console.WriteLine($"----\t---\t---\t----");
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{marks[i, j]}\t");
                }
                Console.Write($"{percent[i]}%");
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            #region
            /*  Console.WriteLine("Enter your number ");
              int num = int.Parse(Console.ReadLine());
              Console.WriteLine(square(num));
              Console.WriteLine("Enter table num");
              int table = int.Parse(Console.ReadLine());
              Console.WriteLine("Enter table limit");
              int limit = int.Parse(Console.ReadLine());
              tabledraw(table, limit);
              Console.WriteLine("Enter first num");
              int first = int.Parse(Console.ReadLine());
              Console.WriteLine("Enter second num");
              int second = int.Parse(Console.ReadLine());
              swap(ref first, ref second);
              Console.WriteLine($"{first} = {second}");
              int a = 2, b = 2;
              add(a, b);
              add(2, 2, 2);
              add(2, 2, 2, 2);
              power();
              Console.WriteLine("Enter your first num");
              int num1 = int.Parse(Console.ReadLine());
              Console.WriteLine("Enter your second num");
              int num2 = int.Parse(Console.ReadLine());
              int gcd = 1;
              for (int i = 1; i <= num1; i++)
              {
                  if (num1 % i == 0 && num2 % i == 0)
                  {
                      gcd = i;

                  }

              }
              Console.WriteLine($"LCM is : {(num1 * num2) / gcd}");
              string[] arr = { "Ego ", "Aura ", "go" };
              arra(arr);
              int[] num = { 1, 2, 3, 4, 5 };
              array(num);
              array(1, 2, 3, 4, 5);
              Console.WriteLine("Enter size of array");
              int size = int.Parse(Console.ReadLine());
              int[] array = new int[size];
              Console.WriteLine("Enter number one by one of array");
              for (int i = 0; i < size; i++)
              {
                  Console.WriteLine($"Enter number {i + 1 } :");
                  array[i] = int.Parse(Console.ReadLine());
              }
              print(array);
              singular array
              int[] arr = new int[5];
              //input for  array
              for (int i = 0; i < 5; i++)
              {
                  Console.WriteLine("Enter arrray element \t");
                  arr[i] = int.Parse(Console.ReadLine());
              }
              // output for array
              for (int i = 0; i < 5; i++)
              {
                  Console.Write($"{arr[i]} \t");
              }
              Console.WriteLine();*/

            //ractangular array
            //int[,] array = new int[3, 3];// row , columns
            ////input
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write("Enter array element \t");
            //        array[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"{array[i, j]} \t");
            //    }
            //}
            #endregion
            #region
            //int[][] jagged = new int[3][];
            //jagged[0] = new int[2];
            //jagged[1] = new int[3];
            //jagged[2] = new int[4];
            //for (int i=0; i < 2; i++)
            //{
            //    Console.Write("Enter elements for 1st Row \t");
            //    jagged[0][i] = int.Parse(Console.ReadLine());
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write("Enter elements for 2st Row \t");
            //    jagged[1][i] = int.Parse(Console.ReadLine());
            //}
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.Write("Enter elements for 3st Row \t");
            //    jagged[2][i] = int.Parse(Console.ReadLine());
            //}
            //for(int i = 0; i < 2; i++)
            //{
            //    Console.Write($"{jagged[0][i]} \t");
            //}
            //Console.WriteLine();
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write($"{jagged[1][i]}\t ");
            //}
            //Console.WriteLine();
            //for (int i = 0; i < 4; i++)
            //{
            //    Console.Write($"{jagged[2][i]} \t");
            //}
            //Console.WriteLine();
            #endregion
            #region
            //int[] array = new int[5];
            //inputData(array);
            //Print(array);
            //string[] freinds = bestbuddy();
            //foreach (string print in freinds)
            //{
            //    Console.Write($"{print} \t");
            //}
            //Console.WriteLine();
            // jagg();
            #endregion
            #region
            //string name = "";
            //string degree = "";
            //string[] sports = new string[3];
            //getInfo(ref name,ref degree ,ref sports);
            //printInfo(name, degree, sports);
            #endregion
            string[,] arr = new string[2,3];
            inputInfo(arr);
            print(arr);
          }
        }
    }
