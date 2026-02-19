using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Sessions
    {
        private string sessionName;
        private List<Department> deptList = new List<Department>();
        private List<Student> studentList = new List<Student>();
        private List<Book> bookList = new List<Book>();
        private Moderator mod;
        public Sessions(Moderator mod,string sessionName)
        {
            this.mod = mod;
            this.sessionName = sessionName;
            deptList = new List<Department>();
            bookList = new List<Book>();
        }
        public override string ToString()
        {
            return string.Format($"THe name of session : {sessionName}");
        }
        public void addDept(Department d)
        {
            deptList.Add(d);
        }
        public void addStudent(Student s)
        {
            studentList.Add(s);
        }
        public void addBook(Book b)
        {
            bookList.Add(b);
        }
        public void printInfo()
        {
            Console.WriteLine($"The session Name : {sessionName}");
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Moderator with id : {mod} host the session of {sessionName}");
            foreach(Department name in deptList)
            {
                Console.WriteLine($"The department name is : {name}");
            }
            foreach(Student name in studentList)
            {
                Console.WriteLine(name);
            }
            foreach(Book title in bookList)
            {
                Console.WriteLine(title);
            }
        }

    }
}
