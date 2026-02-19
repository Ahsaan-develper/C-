using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class AUTOLOAN:LOANS
    {
        private string nameCompany;
        private string model;
        public AUTOLOAN(string nameCompany, string model, string CNIC, string name, int loanNo, int amountLoan):base(CNIC, name, loanNo, amountLoan)
        {
            this.nameCompany = nameCompany;
            this.model = model;
        }
        public override void display()
        {
            Console.WriteLine($"The name of Company : {nameCompany}");
            Console.WriteLine($"The name of model : {model}");
            Console.WriteLine($"The CNIC: {CNIC}");
            Console.WriteLine($"The name of person : {name}");
            Console.WriteLine($"Loan Number : {loanNo}");
            Console.WriteLine($"The amount of loan  : {amountLoan}");
        }
    }
}
