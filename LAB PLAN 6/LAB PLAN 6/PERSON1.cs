using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class PERSON1
    {
        public string name { get; set; }
        public int age { get; set; }
        public PERSON1(string name ,int age)
        {
            this.name = name;
            this.age = age;
        }
        public virtual void display()
        {
            Console.WriteLine($"The  name : {name}");
            Console.WriteLine($"The age   : {age}");
        }
    }
}
