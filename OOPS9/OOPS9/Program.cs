using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS9
{
    class Program
    {
        public static void generateSalary(Employee[] arr )
        {
            foreach(Employee data in arr)
            {
              Console.WriteLine(data.calSalary());
            }
        }
        static void Main(string[] args)
        {
            Employee[] arr = new Employee[3];
            arr[0] = new HOURLY(10, 1000, "ahsan ali", 0.2);
            arr[1] = new SALARIED(10000, "Ahsaan Ali", 0.2);
            arr[2] = new COMISSION(10, "ahsaan ali", 0.2);
            generateSalary(arr);
        }
    }
}