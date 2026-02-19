using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Student
    {
        private string SName;
        private string regNo;
        public List<Course> courseList = new List<Course>();
        public Student(string SName,string regNo)
        {
            this.SName = SName;
            this.regNo = regNo;
        }
        public override string ToString()
        {
            return string.Format($"{SName}-{regNo}");
        }
        public void courseInfo()
        {
            Console.WriteLine($"{SName}- {regNo}");
            Console.WriteLine("----------------------");
            foreach(Course data in courseList)
            {
                Console.WriteLine(data);
            }
        }
    }
}
