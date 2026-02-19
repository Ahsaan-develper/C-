using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class CONTACTS
    {
        private string[] firstName = new string[10];
        private string[] lastName = new string[10];
        private string[] phoneNumber = new string[10];
        private int count = 0;
        public void addInfo()
        {
            if (count > 10)
            {
                Console.WriteLine("The limit is only 10");
                return;
            }
            Console.WriteLine("Enter the First name");
            firstName[count] = Console.ReadLine();
            Console.WriteLine("Enter the Last name");
            lastName[count] = Console.ReadLine();
            Console.WriteLine("Enter the Phone number");
            phoneNumber[count] = Console.ReadLine();
            count++;
            Console.WriteLine("Information added successfully");
        }
        public void printAllContacts()
        {
            if (count == 0)
            {
                Console.WriteLine("No record is found");
                return;
            }
            Console.Write(" My freind directory");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine(" No. | firstName | lastName | PhoneNumber");
            for(int i = 0; i < count; i++)
            {
                Console.Write($"{i + 1}   | {firstName[i]}   | {lastName[i]} | {phoneNumber[i]}\n");
            }
            Console.WriteLine();
        }
        public void searchByFirstName()
        {
            Console.WriteLine("Enter first name to sewarch it");
            string searchName = Console.ReadLine();
            bool found = false;
            Console.WriteLine("The Seach person Account info");
            Console.WriteLine("------------------------------");
            Console.WriteLine("No. | FirstName | Lastname | PhoneNumber");
            for(int i = 0; i < count; i++)
            {
                if (firstName[i].ToLower() == searchName.ToLower())
                {
                    Console.Write($"{i+1} | { firstName[i]} | { lastName[i]} | { phoneNumber[i]}");
                    found = true;
                }
            }
    Console.WriteLine();
            if (!found)
            {
                Console.WriteLine($"The contact of first name is not find");
            }
        }
    }
}