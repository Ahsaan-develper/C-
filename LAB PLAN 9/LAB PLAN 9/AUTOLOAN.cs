using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class AUTOLOAN:LOANS
    {
        protected string comName;
        protected string model;
        public AUTOLOAN(string comName,string model,string CNIC,string name,int loanNumber,int loanAmount):base(CNIC,name,loanNumber,loanAmount)
        {
            this.comName = comName;
            this.model = model;
        }
        public override void print()
        {
            Console.WriteLine($"The company name : {comName}");
            Console.WriteLine($"The model : {model}");
            Console.WriteLine($"The CNIC : {CNIC}");
            Console.WriteLine($"The name : {name}");
            Console.WriteLine($"The loanNumber : {loanNumber}");
            Console.WriteLine($"The loan Amount : {loanAmount}");
        }
    }
}
