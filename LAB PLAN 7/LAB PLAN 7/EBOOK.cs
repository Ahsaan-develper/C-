using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class EBOOK : BOOK
    {
        public string fileSize { get; set; }
        public EBOOK(string fileSize,string isbn,string title,string author):base(isbn,title,author)
        {
            this.fileSize = fileSize;
        }
        public override void displayInfo()
        {
            base.displayInfo();
            Console.WriteLine($"FileSize is :{fileSize}");
        }
    }
}