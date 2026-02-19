using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class savingAccount : bankAccount
    {
        public savingAccount(int balance):base(balance)
        {
                
        }
        public void deposit(int balance)
        {
            if (balance <=20000 && balance > 0)
            {
                base.deposit(balance);
            }
            else
            {
                Console.WriteLine($"The saving account limit : 20000");
            }
            
        }
        public void withdraw(int balannce)
        {
            if (balance <=20000 && balance > 0)
            {
                base.withdraw(balance);
            }
            else
            {
                Console.WriteLine($"The saving account limit : 20000");
            }
        }
    }
}
