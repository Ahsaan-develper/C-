using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Department
    {
        private string depName;
        public List<Professors> professorsList = new List<Professors>();
        public Department(string depName)
        {
            this.depName = depName;
        }
        public void showProDerails()
        {
            Console.WriteLine($"The department name : {depName}");
            Console.WriteLine("----------------------------------");
            foreach(Professors data in professorsList)
            {
                Console.WriteLine(data);
            }
        }
    }
}
