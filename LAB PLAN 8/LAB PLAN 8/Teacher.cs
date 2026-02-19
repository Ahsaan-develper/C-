using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Teacher
    {
        private string teacherName;
        public List<Subject> enrolled = new List<Subject>();
        public Teacher(string teacherName)
        {
            this.teacherName = teacherName;
        }
        public  void displaySubjects()
        {
            Console.WriteLine($"{teacherName} taugh courses to students");
            Console.WriteLine("---------------------------------------");
            foreach(Subject data in enrolled)
            {
                Console.WriteLine($"{data}");
            }
        }
    }
}
