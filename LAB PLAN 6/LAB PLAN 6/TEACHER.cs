using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_6
{
    class TEACHER:PERSON1
    {
        public string subject { get; set; }
        public TEACHER(string name,int age ,string subject):base(name,age)
        {
            this.subject = subject;
        }
        public override void display()
        {
            base.display();
            Console.WriteLine($"The subject : {subject}");
        }
    }
}
