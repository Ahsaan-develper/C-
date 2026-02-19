using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class SPORTSBIKE:BIKE
    {
        public List<string> add = new List<string>();
        public SPORTSBIKE(string companyName, string model, string engineSize, int price) : base(companyName, model, engineSize, price)
        {
        }
        public override void addNew()
        {
            Console.WriteLine("Enter the New Quality sport bike ");
            string enterItem = Console.ReadLine();
            add.Add(enterItem);
        }
        public override void print()
        {
            Console.WriteLine("----------Sports Bike--------");
            Console.WriteLine($"The name of company : {companyName}");
            Console.WriteLine($"The name of model : {model}");
            Console.WriteLine($"The name of engine size : {engineSize}");
            Console.WriteLine($"The price is : {price}");
            Console.WriteLine("Features");
            foreach(string item in add)
            {
                Console.WriteLine($"{item}");
            }
        }
    }
}
