using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class3
    {
        public string name;
        public int age;
        public Class3(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        public void print()
        {
            Console.WriteLine($"The name : {name } \n The Age : {age}");

        }
        public Class3(Class3 std)
        {
            name = std.name;
            age=std.age;
        }
    }
}
