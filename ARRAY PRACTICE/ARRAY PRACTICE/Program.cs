using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_PRACTICE
{
    class Program
    {
        public static void find(int[] arr,int target)
        {
            
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    target =i;//i  ndex value is printed
                    Console.WriteLine($"target : {target}");
                    return;
                }
            }
            Console.WriteLine("Target not found ");
            return  ;
        }
        public static void reverse(int[] arr)
        {
            int start = 0;
            int end =arr.Length-1;
            while(start <= end)
            {
                int temp = arr[start];
                arr[start]    = arr[end];
                arr[end]      = temp;
                start++;
                end--;
            }
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + "\t");
            }
        }
        public static void sum()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            int sum = 0,product=1;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
                product *= arr[i];
            }
            Console.Write("sum :" + sum);
            Console.Write("product :" + product);
        }
        public static  void swap()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            int maxindex = 0;
            int minindex = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > arr[maxindex])
                {
                    maxindex = i;
                }else if (arr[i]<arr[minindex])
                {
                    minindex = i;
                }
                int temp = arr[maxindex];
                arr[maxindex] = arr[minindex];
                arr[minindex] = temp;
            }
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]}\t");
            }
        }
        public static void unique()
        {
            int[] arr = { 1, 2, 3, 3, 2, 1, 5 };
            
            for (int i = 0; i < arr.Length; i++)
            {
                int count = 0;
                for(int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                    }
                }
                if (count == 1)
                {
                    Console.Write($"{arr[i]}\t");
                }
            }
            //Console.WriteLine();
        }
        public static void intersection()
        {
            int[] arr1 = { 1, 2, 3, 4, 5 };
            int[] arr2 = { 1, 2,5,6,7,9,3 };
            for (int i = 0; i < arr1.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < arr2.Length; j++)
                {
                    if (arr1[i] == arr2[j])
                    {
                        count++;
                    }
                }
                if (count >= 1)
                {
                    Console.Write($"{arr1[i]}\t");
                }
            }
        }
        public static void Unique()
        {
            int[] arr = { 1, 2, 3, 5, 3, 2, 1, 4 };
            int ans = 0;
            foreach(int value in arr)
            {
                ans^=value;
            }
            Console.WriteLine(ans);
        }
        public static void maxsub()
        {
            int[] arr = {1,2,3,4,5};
            int cnum = 0, max = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                cnum += arr[i];
                max = cnum;
                if (cnum < 0)
                {
                    cnum = 0;
                }

            }
            Console.Write(max);
        }
        public static void target()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            bool found = false;
            int target = 5;
            for (int i = 0;i < arr.Length; i++) {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if ( arr[i]+ arr[j]== target)
                    {
                        Console.WriteLine($"Target is found  : { target} " );
                        found = true;
                        break;
                    }

                }
            }
            if (!found)
            {
                Console.WriteLine("target is not found");
            }
        }
        public static void pairSum()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            int tar = 20;
            for (int i=0; i < arr.Length; i++)
            {
            for (int j= arr.Length-1; j > 0; j--)
                {
                    if (arr[i] + arr[j] == tar)
                    {
                        Console.WriteLine($"Target is found  :  {tar}");
                        return;
                    }
                }
            }
            Console.WriteLine("Target is not found ");
        }
        public static void majority()
        {
            int[] arr = {1,2,2,2,2,2,3,1,1};
            int num = -1;
            
            for (int i=0; i < arr.Length; i++)
            {
                int fr = 0;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        fr++;
                    }
                }
                if (fr > arr.Length / 2)
                {
                    num = arr[i];
                    break;
                }
            }
            if (num == -1)
            {
                Console.WriteLine("Element is not found " );
            }
            else
            {
                Console.WriteLine("Element is found " + num);
            }
        }
        public static void major()
        {
            int[] arr = { 1, 1, 2, 2, 1, 1 };
            int fr = 0,ans=0;
            for (int i=0; i < arr.Length; i++)
            {
                if (fr == 0)
                {
                    ans = arr[i];
                }
                if (ans == arr[i])
                {
                    fr++;
                }
                else
                {
                    fr--;
                }
            }
            int count = 0;
            foreach(int val in arr)
            {
                if (val == ans)
                {
                    count++;
                }
            }
            if (count > arr.Length / 2)
            {
                Console.WriteLine($"The majority element is {ans}");
            }
            else
            {
                Console.WriteLine($"The majority element is not found");
            }
        }
        //public static void binary()
        //{
        //    double ans = 1;
        //    double x = 2;
        //    long binaryform = 5;
        //    binaryform = n;
        //    if (n < 0)
        //    {
        //        x = 1 / x;
        //        binaryform = -binaryform;
        //    }
        //    while(binaryform > 0)
        //    {
        //        if(binaryform % 2 == 1)
        //        {
        //            ans *= x;
        //        }
        //        x *= x;
        //        binaryform /= 2;
        //    }
        //    Console.WriteLine(ans);
        //}
        public static void binarySearch()
        {
            int[] arr = {12,34,56,78,90};
            int start =0;
            int target = 78;
            int end = arr.Length - 1;
            int found = -1;
            while (start <= end)
            {
                int mid = start + (end - start) / 2;
                if(target >arr[mid])
                {
                   start= mid + 1;
                }else if(target <arr[mid])
                {
                    end = mid - 1;
                }
                else
                {
                   found = mid;
                    break;
                }
            }
            if (found != -1)
            {
                Console.WriteLine($"The Target is {target}");
            }
            else
            {
                Console.WriteLine($"The Target is not found yet");
            }
        }
        public static void rotated()
        {
            int[] arr = { 1, 2, 3, 4, 0, 2, 1 };
            int start = 0;
            int end = arr.Length - 1;
            int found = -1;
            int tar = 0;
            while(start <= end)
            {
                int mid = start + (end - start) / 2;
                if (tar == arr[mid])
                {
                    found = mid;
                    break;
                }
                if(arr[start] <= arr[end])
                {
                    if (arr[start] <= tar && tar <= arr[mid])
                    {
                        end = mid - 1;
                    }
                    else
                    {
                        start = mid + 1;
                    }
                }
                else
                {
                    if (arr[mid] <= arr[end])
                    {
                        if (arr[mid] <=tar && tar <= arr[end])
                        {
                            start=mid + 1;
                        }
                        else
                        {
                            end = mid - 1;
                        }
                    }
                }
            }
            if (found != -1)
            {
                Console.WriteLine($"Target is found {tar}");
            }
            else
            {
                Console.WriteLine($"Target is not found ");
            }
        }
        public static void bubble()
        {
            int[] arr = { 3, 5, 1, 0, 6, 4 };
            int n = arr.Length;
            bool isSwap=false;
            for (int i = 0; i < n-1; i++)
            {
               
                for (int j = 0; j <n- i-1;j++)
                {
                    if (arr[j] > arr[j+1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        isSwap = true;
                    }
                }
            }
            if (!isSwap)
            {
                Console.WriteLine("The array is already sorted ");
                return;
            }
          foreach(int val in arr)
            {
                Console.Write(val + " ");
            }
            Console.WriteLine();
                }
        public static void selection()
        {
            int[] arr = { 5, 6, 1, -2,7, 2,0 };
            int si = 0;
            for (int i=0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
            foreach(int val in arr)
            {
                Console.Write($"{val}  ");
            }
            Console.WriteLine();
        }
        public static void insertion()
        {
            int[] arr = { 3, 1, 7, 2, 5 };
            for(int i = 1; i < arr.Length; i++)
            {
                int curr = arr[i];
                int pre = i - 1;
                while (pre>=0&&arr[pre] >curr)
                {
                    arr[pre + 1] = arr[pre];
                    pre--;
                }
                arr[pre + 1] = curr;
            }
            foreach(int val in arr)
            {
                Console.Write(val + "  ");
            }
            Console.WriteLine();
        }
        public static void reverse()
        {
            char[] arr = { 'a', 'h', 's', 'a', 'a', 'n', 'a', 'l', 'i' };
            int n = arr.Length;
            for (int i = 0; i<n/2; i++)
            {
                char temp = arr[i];
                arr[i] = arr[n-i-1];
                arr[n-i-1] = temp;
            }
            foreach(char val in arr)
            {
                Console.Write($"{val} ");
            }
            Console.WriteLine();
        }
        public static void Rstring()
        {
            string str = "Ahsaan Ali";
            char[] arr = new char[str.Length];
            int index = 0;
            foreach(char val in str)
            {
                arr[index] = val;
                index++;
            }
            Console.WriteLine(arr);
                
                }
        public static void search()
        {
            string[] name = { "Ahsaan ALI", "Ghulam Habib", "Ali Raza" };
            char[][] chararr = new char[name.Length][];
            bool found = false;
            for (int i = 0; i < name.Length; i++)
            {
                chararr[i] = name[i].ToCharArray();
            }
            char ch = 'a';
            for (int i = 0; i < chararr.Length; i++)
            {
                for (int j = 0; j < chararr[i].Length; j++)
                {
                    if (ch == chararr[i][j])
                    {
                        found = true;
                    }
                }
            }
            if (found)
            {
                Console.WriteLine($"The name ch is found");
            }
            else
            {
                Console.WriteLine($"The name ch is not found");
            }
            string search = "raza";
            
            for(int i = 0; i < chararr.Length; i++)
            {
                string nameStr = new string(chararr[i]);
                if (nameStr.Contains(search))
                {
                    found = true;
                }
            }
            if (found)
            {
                Console.WriteLine($"The name {search} is found  ");
            }
            else
            {
                Console.WriteLine("Not found");
            }
        }
        public static void merge()
        {
            int[] arr1 = { 1, 2, 3, 4, 5 };
            int[] arr2 = { 6, 7, 8, 9, 10 };
            int[] mer = new int [ arr1.Length + arr2.Length ];
            for(int i = 0; i < arr1.Length; i++)
            {
                mer[i] = arr1[i];
            }
            for(int j = 0; j < arr2.Length; j++)
            {
                mer[arr1.Length + j] = arr2[j];
            }
            foreach(int val in mer)
            {
                Console.Write(val + " ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            #region 
            //int[] arr = new int[5] { 1, 2, 3, 4, 5 };
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write($"{arr[i] }\t" +
            //        $"");
            //}
            #endregion
            #region
            //int[] arr=new int[5] { 1, 2, 3, 4, 5 };
            //int max = arr[0];
            //int min = arr[0];
            //for(int i = 0;i< arr.Length; i++)
            //{
            //    if (arr[i] > max)
            //    {
            //        max = arr[i];
            //    }
            //    else if (arr[i]<min)
            //    {
            //        min = arr[i];   
            //    }
            //}
            //Console.WriteLine($"max :{max} \t min : {min}");
            #endregion
            //int[] arr = { 2, 3, 4, 5, 6 };
            //find(arr,4);
            //int[] arr = new int[5] { 1, 2, 3, 4, 5 };
            //reverse(arr);
            //int[] arr = { 1, 2, 3, 4, 5 };
            //for (int i = arr.Length-1; i >=0; i--)
            //{
            //    Console.Write(arr[i] + "\t");
            //}
            //sum();
            //swap();
            //  unique();
            //intersection();
            //Unique();
            // maxsub();
            //target();
            //pairSum();
            //majority();
            //major();
            //binary();
            //binarySearch();
            // rotated();
            // bubble();
            //selection();
            //insertion();
            //reverse();
            //Rstring();
            // search();
            merge();
        }
    }
}
