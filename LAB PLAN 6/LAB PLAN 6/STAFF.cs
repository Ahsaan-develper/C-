using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class STAFF:PERSON1
    {
        public string role { get; set; }
        public STAFF(string name , int age ,string role):base(name ,age)
        {
            this.role = role;
        }
        public void dispplay()
        {
            Console.WriteLine($"The member : {role}");
        }
    }
}
