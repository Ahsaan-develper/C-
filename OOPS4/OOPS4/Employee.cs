using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS4
{
    class Employee
    {
        private int id;
        private string name;
        private int age;
        public Employee()
        {

        }
        public Employee(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.Age = age;
        }
        public int ID
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 16 || value > 60)
                {
                    Console.WriteLine("Invalid age");
                    age = 0;
                }
                else
                {
                    age = value;
                }
            }
        }
        public void print()
        {
            Console.WriteLine($"The id   :   {id}");
            Console.WriteLine($"The name :   {name}");
            Console.WriteLine($"The Age   :   {age}");
        }
    }
}
