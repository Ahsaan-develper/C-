using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    class Program
    {

        public static void print(int[] arr)
        {
        foreach(int data in arr)
            {
                Console.WriteLine($"{data} \t");
                
            }
        }
        public static void sort(int[] arr)
        {
            int temp;
            for(int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                   if (arr[i] > arr[j])
                    {
                        temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }
        public static void display(int[] arr)
        {
            for(int i = 0; i < arr.Length; i++)
            {
            Console.WriteLine($"{arr[i]} \t");

            }
        }
        public static void copyArr(int[] arr,int element)
        {
            int[] str = new int[element];
            for(int i=0;i <element; i++)
            {
                str[i]= arr[i];
            }
            for (int i = 0; i < str.Length; i++)
            {
                Console.WriteLine($"{str[i]}");
            }
        }
        static void Main(string[] args)
        {
            //question 1
            //int[] arr = { 1, 2, 3 };
            //print(arr);
            //question 2
            //int[] arr = new int[5];
            //for(int i = 0; i < arr.Length; i++)
            //{
            //Console.WriteLine("Enter array elements");
            //arr[i] = int.Parse(Console.ReadLine());
            //}
            //    int sum = 0;

            //for (int i=0; i<arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine($"sum is :{sum}");
            //question 3
            //int[] arr = new int[5];

            //for (int i=0; i < arr.Length; i++)
            //{
            //Console.WriteLine("Enter array elements");
            //    arr[i] = int.Parse(Console.ReadLine());

            //}
            //int max = arr[0];
            //int min = arr[0];
            //for (int i=0; i < arr.Length; i++)
            //{
            //    if (arr[i] > max)
            //    {
            //        max = arr[i];
            //    }
            //     if (arr[i] < min)
            //    {
            //        min = arr[i];
            //    }

            //}

            //Console.WriteLine($" max :{max}");
            //Console.WriteLine($" min :{min}");
            //question 4
            //string[] arr = { "ali", "habib", "rana" };
            //string word = "gp";
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (word == arr[i])
            //    {
            //        Console.Write("word is  found ");
            //        break;
            //    }
            //    else
            //    {
            //        Console.Write("word is not found ");
            //        break;
            //    }
            //}
            //question 5
            //int[] arr = new int[5];
            //for (int i=0; i < arr.Length; i++)
            //{
            //    Console.WriteLine("Enter elements  of array");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}
            //sort(arr);
            //display(arr);
            //question 6
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
            //copyArr(arr,6);
            //question 7

        }
    }
}
