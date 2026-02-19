using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS9
{
    abstract class LIBRARYITEM
    {
        protected string title;
        protected string author;
        public LIBRARYITEM(string title,string author)
        {
            this.title = title;
            this.author = author;
        }
        public abstract bool issue()
        {
            bool found=false;
            Console.WriteLine("Book is issue or not");
            string input = Console.ReadLine();
            if (input=="yes" || input == "YES")
            {
                Console.WriteLine("Book is issue");
                found = false;
            }
            else
            {
                Console.WriteLine("Book is  not issue and it is available");
                found = true;
            }
            
        }
        public abstract void printInfo();
    }
}
