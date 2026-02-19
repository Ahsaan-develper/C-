using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_14_COMPOSITION
{
    class PRESCIPTION
    {
        private string name;
        private List<MEDICATION> medicins;
        public PRESCIPTION(string name)
        {
            medicins = new List<MEDICATION>();
            medicins.Add(new MEDICATION("PANADOL", "EXTRA"));
            medicins.Add(new MEDICATION("TAFAST", "149mg"));
            this.name = name;

        }
        public void print()
        {
            Console.WriteLine($"The name of patient : {name}");
            Console.WriteLine("-------------------------------");
            foreach(MEDICATION data in medicins)
            {
                Console.WriteLine(data);
            }
        }
    }

}
