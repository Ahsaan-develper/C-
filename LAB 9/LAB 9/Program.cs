using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Program
    {
        static void Main(string[] args)
        {
            Sessions s = new Sessions(new Moderator("101"), "Ahsan");
            s.addDept(new Department("DCS"));
            s.addDept(new Department("FBS"));
            s.addDept(new Department("FD"));
            s.addStudent(new Student("1127", "Ahsaan Ali"));
            s.addStudent(new Student("1130", "Ali"));
            s.addBook(new Book("Gladiator ", "Ali"));
            s.addBook(new Book("Red ONe", "Ahsaan ALI"));
            s.printInfo();
        }
    }
}
