using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPS7
{
    class Car
    {
        private string make;
        private string model;
        private int year;
        public Car(string make,string model,int year)
        {
            this.make = make;
            this.model = model;
            this.year = year;
        }
        public void displayDetails()
        {
            Console.WriteLine($" The make  : \t{make}\n The model : \t{model}\n The year  : \t{year}");
        }
    }
}
