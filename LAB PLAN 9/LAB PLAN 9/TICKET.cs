using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_9
{
     public abstract class TICKET
    {
        protected int tNumber;
        protected string date;
        protected string time;
        public TICKET(int tNumber,string date,string time)
        {
            this.tNumber = tNumber;
            this.date = date;
            this.time = time;
        }
        public abstract void display();
    }
}