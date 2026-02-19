using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops
{
    class book
    {
        private string title;
        private string author;
        private float price;
       public book()
        {
            title = "OOP";
            author = "Name";
        }
        public book(string tl, string ar)
        {
            title = tl;
            author = ar;
        }
        public void print1()
        {
            Console.WriteLine($"Title \t{title}");
            Console.WriteLine($"author \t{author}");
            
        }
        public book (string tl , string ar,float pr)
        {
            title  = tl;
            author = ar;
            price  = pr;
        }
        public void print()
        {
            Console.WriteLine($"Title \t{title}");
            Console.WriteLine($"author \t{author}");
            Console.WriteLine($"price \t{price}");
        }

    }
}
