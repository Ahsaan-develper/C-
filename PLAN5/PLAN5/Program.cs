using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Program
    {
        static void Main(string[] args)
        {
            //Fraction f = new Fraction(10,100);
            //f.display();
            //Person p = new Person("Ahsaan Ali", 19);
            //p.display();
            //Person p1 = new Person("Ali", 19);
            //p1.display();
            //Rectangle R = new Rectangle(5,5);
            //R.area();
            //R.perimeter();
            //TemperatureConverter t = new TemperatureConverter();
            //t.convert(123);
            //Quadratic q = new Quadratic() ;
            //q.input();
            //q.calculate();
            //q.check();
            //q.display();
            //Student s = new Student("Ahsaan Ali", "27");
            //s.addMarks(12);
            //s.addMarks(12);
            //s.addMarks(12);
            //s.addMarks(12);
            //s.addMarks(12);
            //s.avg();
            //s.info();
            CONTACTS C = new CONTACTS();
            while(true)
            {
                Console.WriteLine("Information Directory");
                Console.WriteLine("1.Add Info");
                Console.WriteLine("2.Display all Info");
                Console.WriteLine("3.Search specific First name record");
                Console.WriteLine("4.Exit system");
                int choice =int.Parse( Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        C.addInfo();
                        break;
                    case 2:
                        C.printAllContacts();
                        break;
                    case 3:
                        C.searchByFirstName();
                        break;
                    case 4 :
                        Console.WriteLine("Exit The system");
                        return;
                    default:
                        Console.WriteLine("You enter invalid choice");
                        break;
                }
            } 
        }
    }
}
