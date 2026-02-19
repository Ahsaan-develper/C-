using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS12ASSOCIATION
{
    class COURSE
    {
        private string code;
        private string title;
        public List<STUDENT> enrolledStudents = new List<STUDENT>();
        public COURSE(string code ,string title)
        {
            this.code = code;
            this.title = title;
        }
        public override string ToString()
        {
            return string.Format($"{code}- {title}");
        }
        public void courseInfo()
        {
            Console.WriteLine($"{code} - {title}");
            Console.WriteLine("----------------------------------");
            foreach (STUDENT data in enrolledStudents)
            {
                Console.WriteLine($"{data}");
            }
        }
       
    }
}
