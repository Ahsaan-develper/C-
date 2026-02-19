using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Subject
    {
        private string subjectCode;
        private string subjectName;
        public Subject(string subjectCode,string subjectName)
        {
            this.subjectCode = subjectCode;
            this.subjectName = subjectName;
        }
        public override string ToString()
        {
            return string.Format($"{subjectCode}- {subjectName}");
        }
    }
}
