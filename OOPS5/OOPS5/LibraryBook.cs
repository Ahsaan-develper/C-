using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS5
{
    class LibraryBook
    {
        private string title;
        private string author;
        private bool isAvailable;
        public LibraryBook(string title,string author,bool isAvailable)
        {
            this.title = title;
            this.author = author;
            this.isAvailable = isAvailable;
        }
        public LibraryBook(LibraryBook book)
        {
            title = book.title;
            author = book.author;
            isAvailable = book.isAvailable;
        }
        public string Title
        {
            get { return title; }
        }
        public string Author
        {
            get { return author; }
        }
        public void print()
        {
            Console.WriteLine($"The book title is {Title}\nThe author is {Author}");
        }
        public void borrowBook()
        {
            if (isAvailable)
            {
                isAvailable = false;
                Console.WriteLine($"{title } is borrow");
            }
            else
            {
                Console.WriteLine($"{title } is not available");
            }
        }
        public void returnBook()
        {
            if (isAvailable)
            {
                isAvailable = true;
                Console.WriteLine($"{title} has bee return ");
            }
          
        }
        public void displayStatus()
        {
            string status;
            if (isAvailable)
            {
                 status = "Available";
            }
            else
            {
                status = "Not Available";
            }
            Console.WriteLine($"The title is {title}\n The author is {author} \n The book is {status}");
        }
    }
}
