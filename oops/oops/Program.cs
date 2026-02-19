using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops
{
    class Program
    {
        static void Main(string[] args)
        {
            book b1 = new book("GOKU","venom");
            book b2 = new book("Java","DCS");
            book b3 = new book("CSS", "goku");
            book b4= new book("html", "Got");
            book b5 = new book("english", "ali");
            // bk.title = "Software testing";
            // bk.author = "Ahsaan Ali";
            // Console.WriteLine(bk.title);
            // Console.WriteLine(bk.author); 
            b1.print1();
            Console.WriteLine();
            b2.print1();
            Console.WriteLine();
            b3.print1();
            Console.WriteLine();
            b4.print1();
            Console.WriteLine();
            string t, a;
            float p;
            Console.WriteLine("enter title of book");
            t = Console.ReadLine();
            Console.WriteLine("enter author of book");
            a = Console.ReadLine();
            Console.WriteLine("enter price of book");
            p =int.Parse( Console.ReadLine());
            book bk = new book(t, a,p);
            bk.print();
        }
    }
}
