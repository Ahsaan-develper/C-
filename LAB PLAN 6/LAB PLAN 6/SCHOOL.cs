using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class SCHOOL

    {
       
        
       public List<PERSON1> individual = new List<PERSON1> ();
        public void addPerson(PERSON1 detail)
        {
            individual.Add(detail);
        }
        public void displayall()
        {
            Console.WriteLine("All individuals in school........");
            foreach(PERSON1 person in individual)
            {
                person.display();
            }
        }
        public void searchByName()
        {
            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();

            bool found = false; // Flag to check if name exists

            foreach (PERSON1 person in individual)
            {
                if (person.name == name) // Checking if the name matches
                {
                    Console.WriteLine($"The name '{name}' is present.");
                    found = true;
                    break; // Exit loop once found
                }
            }

            if (!found)
            {
                Console.WriteLine($"The name '{name}' does not exist.");
            }
        }

    }
}
