using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Person
    {
        private string name;
        private int age;
        public Person()
        {
            name = "Unknown";
            age = 0;
        }
        public Person(string name,int age)
        {
            this.name = name;
            this.age = age;
        }
        public void display()
        {
            Console.WriteLine($"Hi ! My name is {name} \n My age is {age}");
            Console.WriteLine("-----------------------------------");
        }
    }
}
