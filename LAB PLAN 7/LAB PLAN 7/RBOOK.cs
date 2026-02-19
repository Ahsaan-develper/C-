using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class RBOOK : PRINTBOOK
    {
        public string librariansection { get; set; }

        public RBOOK(string librarianSection ,string noOfPages,string isbn,string title,string author):base(noOfPages,isbn,title,author)
        {
            this.librariansection = librariansection;
        }

        public override void displayInfo()
        {
            base.displayInfo();
            Console.WriteLine($"The librarian section : {librariansection}");
        }
    }
}