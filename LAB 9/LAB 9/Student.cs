using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Student
    {
        private string name;
        private string regNo;
        public Student(string regNo, string name)
        {
            this.regNo = regNo;
            this.name = name;
        }
        public override string ToString()
        {
            return string.Format($"The regNo : {regNo} and the Name : {name}");
        }
    }
}
