using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    abstract class LOANS
    {
        protected string CNIC;
        protected string name;
        protected int loanNumber;
        protected int loanAmount;
        public LOANS(string CNIC, string name,int loanNumber,int loanAmount)
        {
            this.CNIC = CNIC;
            this.name = name;
            this.loanNumber = loanNumber;
            this.loanAmount = loanAmount;
        }
        public abstract void print();

    }
}
