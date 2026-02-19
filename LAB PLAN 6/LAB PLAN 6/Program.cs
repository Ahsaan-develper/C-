using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class Program
    {
        static void Main(string[] args)
        {
            //PERSON p  =new STUDENT("Ahaan Ali", 19, "1127", "BSSE");
            //   p.printInfo();
            //RECTANGLE R = new RECTANGLE(10, 10);
            //R.calArea();
            //CIRCLE C = new CIRCLE(4);
            ////C.calArea();
            //Console.WriteLine("Current Account Info");
            //Console.WriteLine("-----------------------------------");
            //currentAccount C = new currentAccount(0);
            //C.deposit(30000);
            //C.withdraw(1000);          
            //Console.WriteLine("Saving Account Info");
            //Console.WriteLine("-----------------------------------");
            //savingAccount S = new savingAccount(0);
            //S.deposit(30000);
            //S.withdraw(1000);
            SCHOOL school = new SCHOOL();
            school.addPerson(new STUDENT1("ali", 20, "64", "bsse"));
            school.addPerson(new STUDENT1("ahsaan", 30, "8384", "bsse"));
            school.addPerson(new TEACHER("goku", 45, "english"));
            school.addPerson(new TEACHER("vegeto", 90, "physics"));
            school.addPerson(new STAFF("balck", 45, "librarian"));
            school.displayall();
            school.searchByName();
        }
    }
}
