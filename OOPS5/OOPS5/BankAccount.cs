using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS5
{
    class BankAccount
    {
        private string accountNo;
        private string name;
        private double balance;
        public BankAccount(string accountNo,string name,double balance)
        {
            this.accountNo = accountNo;
            this.name = name;
            this.balance = balance;
        }
        public double AccountNo
        {
            get{ return AccountNo; }
        }
        public void dispalyNo()
        {
            Console.WriteLine($"The accountNo of holder is {accountNo}");      
        }
        public string Name
        {
            get{return name; }
        }
        public void dispalyname()
        {
            Console.WriteLine($"The account name of holder is {name}");
        }
        public void deposit(double amount)
        {
            balance += amount;
          //  Console.WriteLine($"Balance : {balance}");
        }
        public void withdraw(double amount)
        {
            balance -= amount;
         //   Console.WriteLine($"Balance : {balance}");
        }
        public void displayBalance()
        {
            Console.WriteLine($"Balance : {balance}");
        }
        public BankAccount(BankAccount A)
        {
            accountNo = A.accountNo;
            name = A.name;
            balance = A.balance;
        }
    }
}
