using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    abstract class STUDENTS
    {
        protected string CNIC;
        protected string name;
        protected string fName;
        protected string cellNumber;
        public STUDENTS(string CNIC, string name, string fName, string cellNumber)
        {
            this.CNIC = CNIC;
            this.name = name;
            this.fName = fName;
            this.cellNumber = cellNumber;
        }
        public abstract void display();
    }
}
