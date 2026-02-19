using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS5
{
    #region
    class Person
    {
        //   private string name;
        //   private int age;
        
        public void displayDetails()
        {
            Console.WriteLine($"The name is : {Name}\n The age is : {Age}");
        }
        public string Name { get; set; }
        public int Age { get; set; }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        
        public void isAdult()
        {
            if (Age <= 18)
            {
                Console.WriteLine("True");
            }
            else
            {
                Console.WriteLine("False");
            }
        }
        public void celeBIrth()
        {
            Age++;
        }
        public Person(Person q)
        {
            Name = q.Name;
            Age = q.Age;
        }

        #endregion
    }
}
