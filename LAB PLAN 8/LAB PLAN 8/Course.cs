using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Course
    {
        private string courseTitle;
        private string courseCode;
        public List<Student> studentsList = new List<Student>();
        public Course(string courseTitle,string courseCode)
        {
            this.courseCode = courseCode;
            this.courseTitle = courseTitle;
        }
        public string Name
        {
            get { return courseTitle; }
            set { courseTitle = value; }
        }
        public override string ToString()
        {
            return string.Format($"{courseCode}-{courseTitle}");
        }
        public void studentInfo()
        {
            Console.WriteLine($"The {courseTitle} study by students");
            Console.WriteLine("------------------------------------");
            foreach(Student data in studentsList)
            {
                Console.WriteLine($"{data}");
            }
        }
    }
}
