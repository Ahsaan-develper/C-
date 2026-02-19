using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class1
    {
        public string name { get; set; }
        public  int age { get; set; }
        public Class1(string name,int age)
        {
            this.name = name;
            this.age = age;
        }

        public void print()
        {
            Console.WriteLine($"The name : {name } \n The Age : {age}");

        }
    }
}
