using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS6
{
    class Student
    {
        private string name;
        private double cgpa;
        public Student(string thename)
        {
            name = thename;
        }
        public Student (double thecgpa)
        {
            
           thecgpa=Checkcgpa(thecgpa);
        }
        public Student(string thename, double thecgpa)
        {
          name =thename;
            
           thecgpa= Checkcgpa(thecgpa);
        }
        public void print()
        {
            Console.WriteLine($"The name {name} \n The cgpa {cgpa}");
            Console.WriteLine("--------------------------------");
        }
        public double Checkcgpa(double thecgpa)
        {
            if (thecgpa<0||thecgpa > 4)
            {
                cgpa = 0;
                Console.WriteLine("Invalid cgpa so we set it to 0!!!");
            }
            else
            {
                cgpa = thecgpa;
                return cgpa;
            }
        }
    }
}
