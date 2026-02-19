using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INHERITANCE
{
    class EMPLOYEE
    {
        private int id;
        private string name;
        private int salery;
        private string des;
        public void setData(int id,string name,int salery,string des)
        {
            this.id = id;
            this.name = name;
            this.salery = salery;
            this.des = des;
        }
        public void print()
        {
            Console.WriteLine($"EMPLOYEE INFORMATION");
            Console.WriteLine($"id : {id}");
            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Salery : {salery}");
            Console.WriteLine($"des : {des}");
        }
    }
}
