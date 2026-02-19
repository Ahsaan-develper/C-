using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS5
{
    class Program
    {
        static void Main(string[] args)
        {
            Person P = new Person("Ahsaan ALi", 19);
            //P.displayDetails();
            //  Person d = new Person("Ahsan ", 19);
            //    d.isAdult();
            //    d.celeBIrth();
            //    d.displayDetails();
            //Deep copy;
            //Person p1 = new Person(P);
            //p1.Name = "Abubakar";
            //p1.displayDetails();
            //Console.WriteLine("----------------------------");
            //P.displayDetails();
            //////shallow copy
            //Person p3=p1;
            //p3.Name = "Goku";
            //p3.displayDetails();
            //Console.WriteLine("----------------------------");
            //p1.displayDetails();
            //BankAccount b = new BankAccount("112","Ahsan",0);
            //b.dispalyNo();
            //b.dispalyname();
            //b.deposit(100000);
            //b.withdraw(10000);
            //b.displayBalance();
            ///shallow copy
            //BankAccount A = b;
            //A.dispalyNo();
            //A.dispalyname();
            //A.deposit(10000);
            //A.withdraw(1000);
            //A.displayBalance();
            //LibraryBook b = new LibraryBook("Venom ", "Ahsaan", false);
            //b.print();
            //Console.WriteLine("-----------------------------------------");
            //b.displayStatus();
            //Console.WriteLine("-----------------------------------------");
            //b.borrowBook();
            //Console.WriteLine("-----------------------------------------");
            //b.returnBook();
            //LibraryBook c = new LibraryBook("Last dance ", "Goku", true);
            //c.print();
            //Console.WriteLine("-----------------------------------------");
            //c.displayStatus();
            //Console.WriteLine("-----------------------------------------");
            //c.borrowBook();
            //Console.WriteLine("-----------------------------------------");
            //c.returnBook();
            //LibraryBook book1 = new LibraryBook("venom", "Ahsaan Ali", true);
            //LibraryBook book2 = new LibraryBook(book1);
            //book1.borrowBook();
            //book2.borrowBook();
            //Console.WriteLine("-----------------------------------------");
            //book1.displayStatus();
            //book2.displayStatus();
            //Console.WriteLine("-----------------------------------------");
            //book1.returnBook();
            //book2.returnBook();
            //Console.WriteLine("-----------------------------------------");
            //book1.displayStatus();
            //book2.displayStatus();
            UML u = new UML("1123", "Ahsaan ali", 'A');
            u.display();
            Console.WriteLine("-----------------------------------------");
            u.next();
            Console.WriteLine("-----------------------------------------");
            u.display();
        }
    }
}