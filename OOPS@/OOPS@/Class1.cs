using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_
{
    class Pasta
    {
        private string name;
        private string cheese;
        private string size;
        public Pasta(string name, string cheese, string size)
        {
            this.name = name;
            this.cheese = cheese;
            this.size = size;
        }
        public void printPasta()
        {
            Console.WriteLine($"Name : {name} \n Cheese : {cheese}\n Size : {size}");
        }
        
    }
}
