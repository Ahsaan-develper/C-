using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LOGIC_BUILDING
{
    class Program
    {
        static void Main(string[] args)
        {
            //int[] arr = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4 };
            //int num=0;
            //Array.Sort(arr);
            //int fre = 1;
            //for (int i = 1; i < arr.Length; i++)
            //{
            //    if (arr[i] == arr[i - 1])
            //    {
            //        fre++;
            //    }
            //    else
            //    {
            //        Console.WriteLine($"The {arr[i - 1] }repeated {fre} times");
            //    }
            //}
            //int num = 1223334444;
            //int[] fre = new int[10];
            //while (num > 0)
            //{
            //    int digit = num % 10;
            //    fre[digit]++;
            //    num = num / 10;
            //}
            //for(int i = 0; i < fre.Length; i++)
            //{
            //    Console.WriteLine($"The {i} digit {fre[i]}");
            //}
            //int num = 12233344;
            //int[] fre = new int[15];
            //while (num > 0)
            //{
            //    int digit = num % 10;
            //    fre[digit]++;
            //    num /= 10;
            //}
            //int max = 0;
            //for(int i = 0; i < fre.Length; i++)
            //{
            //    if (fre[i] > max)
            //    {
            //        max = fre[i];
            //    }
            //}
            //Console.WriteLine($"The {max} repeated {max} times");
            //int num = 1122334566;
            //int[] fre = new int[10];
            //while (num > 0)
            //{
            //    int digit = num % 10;
            //    fre[digit]++;
            //    num /= 10;
            //}
            //int min = 1;
            //for(int i = 0; i < fre.Length; i++)
            //{
            //    if (fre[i] == min)
            //    {
            //        min = fre[i];
            //       break;
            //    }
            //}
            //Console.WriteLine($"The {min} is {min}");
            int num =1122334566;
            string str = num.ToString();
            for(int i = 0; i < str.Length; i++)
            {
                char digit = str[i];
                if (str.IndexOf(digit) == str.LastIndexOf(digit))
                {
                    Console.WriteLine($"First non repeating digit is {digit}");
                    return;
                }
            }
            Console.WriteLine($"The digit is not repeat");
        }
    }
}
