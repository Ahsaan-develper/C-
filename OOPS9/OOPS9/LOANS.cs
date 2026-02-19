using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    abstract class LOANS
    {
        public string CNIC;
        public string name;
        public int loanNo;
        public int amountLoan;
        public LOANS(string CNIC, string name, int loanNo, int amountLoan)
        {
            this.CNIC = CNIC;
            this.name = name;
            this.loanNo = loanNo;
            this.amountLoan = amountLoan;
        }
        public abstract void display();
     }
}
