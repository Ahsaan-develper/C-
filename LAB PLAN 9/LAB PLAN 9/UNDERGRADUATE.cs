using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class UNDERGRADUATE:STUDENTS
    {
        private string degree;
        public UNDERGRADUATE(string degree,string CNIC,string name,string fName,string cellNumber) :base(CNIC,name,fName,cellNumber)
        {
            this.degree = degree;
        }
        public override void display()
        {
            Console.WriteLine($"The name of program : {degree}");
            Console.WriteLine($"The CNIC : {CNIC}");
            Console.WriteLine($"The name : {name}");
            Console.WriteLine($"The father name : {fName}");
            Console.WriteLine($"The cell number : {cellNumber}");
        }
    }
}
