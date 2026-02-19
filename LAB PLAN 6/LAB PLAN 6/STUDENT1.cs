using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class STUDENT1:PERSON1
    {
        public string  grade { get; set; }
        public string degree { get; set; }
        public STUDENT1(string name ,int age ,string grade,string degree):base(name,age)
        {
            this.grade = grade;
            this.degree = degree;
        }
        public override void display()
        {
            base.display();
            Console.WriteLine($"The grade : {grade}");
            Console.WriteLine($"The degree : {degree}");

        }
    }
}
