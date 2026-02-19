using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS7
{
    class BankAccount
    {
        private string accountNumber;
        private string accountHolderName;
        private double balance;
        public BankAccount(string accountNumber, string accountHolderName, double balance)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.balance = balance;
        }
        public void deposit(double amount)
        {
            balance += amount;
                }
        public void withdraw(double with)
        {
            if (with>balance)
            {
                Console.WriteLine("Sorry ! You dont have enough balance");
            }
            else
            {
                balance -= with;
            }
           
        }
        public void display()
        {
            Console.WriteLine($"The Account number is {accountNumber}\n The account name is : {accountHolderName}\nThe Balance is {balance} ");
            Console.WriteLine("----------------------------------------------------------");
        }
                }
}
