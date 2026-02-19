using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_6
{
    public class STUDENT : PERSON
    {
        private string regNo;
        private string degreeProgram;
        public STUDENT( string name, int age ,string regNo,string degreeProgram):base(name,age)
        {
            this.regNo = regNo;
            this.degreeProgram = degreeProgram;
        }
        
        public int Property
        {
            get => default(int);
            set
            {
            }
        }

        public void printInfo()
        {
            base.printInfo();
            Console.WriteLine($"The regNo : {regNo}");
            Console.WriteLine($"The program : {degreeProgram}");
        }
    }
}