using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class FULLTIMEEMPLOYEE : EMPLOYEE
    {
        public FULLTIMEEMPLOYEE(string ID , string name ,int salaryPerHour,int hour):base(ID,name ,salaryPerHour,hour)
        {
          
        }
       
        public override void caculateSalary()
        {
            Console.WriteLine("Full Time Employee Info");
            Console.WriteLine($"The salary : {salaryPerHour * hour+10000}");
        }
    }
}