using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS5
{
    class UML
    {
        public string regNo { get; }
        public string name { get; set; }
        public char grade { get; set; }
        public UML(string regNo,string name,char grade)
        {
            this.regNo = regNo;
            this.name = name;
            this.grade = grade;
        }
        public void display()
        {
            Console.WriteLine($"The RegNO is {regNo}\n The Name is {name}\n The grade is {grade}");
        }
        public void next()
        {
           if(grade>='A' && grade <= 'F')
            {
                Console.WriteLine($"{name} has been promoted to next grade");
                grade++;
            }
            else
            {
                Console.WriteLine($"{name} is already at highest grade"); ;
            }
        }
    }
}
