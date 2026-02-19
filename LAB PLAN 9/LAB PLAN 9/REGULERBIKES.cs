using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class REGULERBIKES:BIKE
    {
        public List<string> add = new List<string>();
        private int seatCapacity = 2;
        public REGULERBIKES(string companyName,string model,string engineSize,int price) :base(companyName,model,engineSize,price)
        {

        }
        public override void addNew()
        {
            Console.WriteLine("Enter the New Quality of regular bike ");
            string enterItem = Console.ReadLine();
            add.Add(enterItem);
        }
        public override void print()
        {
            Console.WriteLine("----------Regular Bike--------");
            Console.WriteLine($"The capacity is : {seatCapacity}");
            Console.WriteLine($"The name of company : {companyName}");
            Console.WriteLine($"The name of model : {model}");
            Console.WriteLine($"The name of engine size : {engineSize}");
            Console.WriteLine($"The price is : {price}");
            Console.WriteLine("Qualities:");
            foreach (string item in add)
            {
                Console.WriteLine($"- {item}");
            }
        }
    }
}
