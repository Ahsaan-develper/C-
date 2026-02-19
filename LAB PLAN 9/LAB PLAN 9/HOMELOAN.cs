using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class HOMELOAN:LOANS
    {
        private string area;
        private string address;
        public HOMELOAN(string area, string address, string CNIC, string name, int loanNumber, int loanAmount) : base(CNIC, name, loanNumber, loanAmount)
        {
            this.area = area;
            this.address = address;
        }
        public override void print()
        {
            Console.WriteLine($"The area name  : {area}");
            Console.WriteLine($"The address : {address}");
            Console.WriteLine($"The CNIC : {CNIC}");
            Console.WriteLine($"The name : {name}");
            Console.WriteLine($"The loanNumber : {loanNumber}");
            Console.WriteLine($"The loan Amount : {loanAmount}");
        }
    }
}
