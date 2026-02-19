 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS7
{
    class Program
    {
        static void Main(string[] args)
        {
            //Car c = new Car("Frari", "Frari Roma", 2020);
            //c.displayDetails();
            //    BankAccount b = new BankAccount("1234 ", "Ahsaan Ali ",0);
            //    b.display();
            //    BankAccount b1 = new BankAccount("234","Ali",0);
            //    b1.deposit(10000);

            //    b1.withdraw(100000);
            //    b1.display();
            Ractangle r = new Ractangle(5,5);
            Console.WriteLine($"The area : { r.area()}");
            Console.WriteLine($"The primeter : { r.perimeter()}");
            Console.WriteLine($"The square is :{r.square()}");
        }
    }
}
