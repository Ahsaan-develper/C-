using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS9
{
    abstract class Employee
    {
        protected string name;
        protected double taxRate;
        public Employee(string name,double taxRate)
        {
            this.name = name;
            this.taxRate = taxRate;
        }
        public abstract double calSalary();
    }
}
