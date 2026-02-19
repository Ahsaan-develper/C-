using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_9
{
    public class PLAYSTICKET : TICKET
    {
        private string actor;
        private string actress;
        public PLAYSTICKET(string actor,string actress,int tNumber,string date,string time):base(tNumber,date,time)
        {
            this.actor = actor;
            this.actress = actress;
        }
        public override void display()
        {
            Console.WriteLine($"The name of actor : {actor}");
            Console.WriteLine($"The name of actress : {actress}");
            Console.WriteLine($"The ticket nuumber : {tNumber}");
            Console.WriteLine($"The date  : {date}");
            Console.WriteLine($"The time : {time}");
        }
    }
}