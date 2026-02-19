using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Professor
    {
        private string proName;
        private string proCode;
        public List<Course> listofCourse = new List<Course>();
        public Professor(string proName,string proCode)
        {
            this.proCode = proCode;
            this.proName = proName;
        }
        public override string ToString()
        {
            return string.Format($"{proName}- {proCode}");
        }
        public void course()
        {
            Console.WriteLine($"{proName} is teaching Courses ");
            Console.WriteLine("---------------------------------");
            foreach(Course data in listofCourse)
            {
              Console.WriteLine(data);
            }
        }
        public void procourse(Course c)
        {
            Console.WriteLine($"{proName} teaches only {c.Name}");
        }
    }
}
