using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_9
{
    public class CRICKETTICKET : TICKET
    {
        private string teamName;
        public CRICKETTICKET(string teamName, int tNumber, string date, string time) : base(tNumber, date, time)
        {
            this.teamName = teamName;
        }
        public override void display()
        {
           
            Console.WriteLine($"The name of cricket team  : {teamName}");
            Console.WriteLine($"The ticket nuumber : {tNumber}");
            Console.WriteLine($"The date  : {date}");
            Console.WriteLine($"The time : {time}");
        }
    }
}