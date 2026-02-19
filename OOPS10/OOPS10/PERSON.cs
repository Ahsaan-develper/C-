using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS10
{
    class PERSON
    {
        protected string name ;
        protected string id;
        protected float allowance;
        protected int salary;
        public PERSON()
        {

        }
        public PERSON(string name ,string id,int salary)
        {
            this.name = name;
            this.id = id;
            this.salary = salary;
        }
        public virtual float bonus()
        {
            return  allowance= 12 * salary / 100;
        }
        public void display()
        {

            Console.WriteLine($"The name : {name}");
            Console.WriteLine($"The is   : {id}");
            Console.WriteLine($"The is  : {salary}");
            Console.WriteLine($"The allowance : {allowance}");
        }
    }
}
