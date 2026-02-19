using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class GRADUATEcs:STUDENTS
    {
        protected string areaName;
        public GRADUATEcs(string areaName, string CNIC, string name, string fName, string cellNumber) : base(CNIC, name, fName, cellNumber)
        {
            this.areaName = areaName;
        }
        public override void display()
        {
            Console.WriteLine($"The name of area of research lab  : {areaName}");
            Console.WriteLine($"The CNIC : {CNIC}");
            Console.WriteLine($"The name : {name}");
            Console.WriteLine($"The father name : {fName}");
            Console.WriteLine($"The cell number : {cellNumber}");
        }
    }
}
