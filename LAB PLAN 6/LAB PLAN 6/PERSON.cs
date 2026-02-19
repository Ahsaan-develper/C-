using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_6
{
    public class PERSON
    {
        private string name;
        private int age;
        public PERSON()
        {

        }
        public PERSON(string name,int age)
        {
            this.name = name;
            this.age = age;
        }
        public void printInfo()
        {
            Console.WriteLine($"The Name : {name}");
            Console.WriteLine($"The age : {age}");
        }
    }
}