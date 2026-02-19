using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class PARTTIMEEMPLOYEE : EMPLOYEE
    {
        public PARTTIMEEMPLOYEE(string ID,string name ,int salaryPerHour,int hour):base(ID,name ,salaryPerHour,hour)
        {

        }
      
        public override void caculateSalary()
        {
            Console.WriteLine("Part Time Employee Info");
            Console.WriteLine($"The salary of part time employee is {salaryPerHour * hour+5000}");
        }
    }
}