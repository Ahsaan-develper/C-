using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class currentAccount : bankAccount
    {
        public currentAccount(int balance):base(balance)
        {

        }
        public void deposit(int balance)
        {
            if (balance <= 50000 && balance > 0)
            {
                base.deposit(balance);
            }
            else
            {
                Console.WriteLine($"The current account limit : 50000");
            }

        }
        public void withdraw(int balance)
        {
            if (balance <=50000 && balance > 0)
            {
                base.withdraw(balance);
            }
            else
            {
                Console.WriteLine($"The current account limit : 50000");
            }
        }
    }
}
