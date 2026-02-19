using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class bankAccount
    {
        protected int balance;
        protected int dep;
        public bankAccount(int balance)
        {
            this.balance = balance;
        }
        public void deposit(int balance)
        {
            dep += balance;
            Console.WriteLine($"The balance after deposit : {dep}");
        }
        public void withdraw(int balance)
        {
            dep -= balance;
            Console.WriteLine($"The balance after withdraw: {dep}");
        }
    }
}
