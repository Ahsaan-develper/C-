using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class BOOK
    {
        public string isbn { get; set; }
        public string  title { get; set; }
        public string author { get; set; }
        public BOOK(string isbn,string title,string author)
        {
            this.isbn = isbn;
            this.title = title;
            this.author = author;
        }
        public virtual void displayInfo()
        {
            Console.WriteLine($"The isbn : {isbn} \n The Title : {title} \n The author : {author}");
        }
    }
}