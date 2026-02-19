using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class EMPLOYEE
    {
        protected string ID;
        protected string name;
        protected int salaryPerHour;
        protected int hour;
        public EMPLOYEE(string ID,string name,int salaryPerHour,int hour)
        {
            this.ID = ID;
            this.name = name;
            this.salaryPerHour = salaryPerHour;
            this.hour = hour;
        }

        public virtual void caculateSalary()
        {

            Console.WriteLine($"The salary is : {salaryPerHour * hour}");
        }
    }
}