using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS12ASSOCIATION
{
    class STUDENT
    {
        private string name;
        private string regNo;
        public List<COURSE> Course = new List<COURSE>();
        public STUDENT(string name , string regNo)
        {
            this.name = name;
            this.regNo = regNo;
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        //public void studentInfo()
        //{
        //    Console.WriteLine($"{regNo} \t {name}");
        //}
        public void Courslist()
        {
            foreach(COURSE data in Course)
            {
                Console.WriteLine($"{data}");
            }
        }
        public override string ToString()
        {
            return string.Format($"{regNo} \t {name}");
        }
    }
}
