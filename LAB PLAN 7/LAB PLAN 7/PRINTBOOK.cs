using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class PRINTBOOK : BOOK
    {
        public string noOfPages { get; set; }
        public PRINTBOOK(string noOfPages,string isbn,string tilte,string author):base(isbn,tilte,author)
        {
            this.noOfPages = noOfPages;
        }

        public override void displayInfo()
        {
            base.displayInfo();
            Console.WriteLine($"The no of pages : {noOfPages}");
        }
    }
}