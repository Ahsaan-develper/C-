using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class4
    {

        private string name;
        private int id;
        public static int nextID { get; set; }
        public Class4(string name)
        {
            this.name = name;
            this.id = id;
            id = nextID++;
        }

        public void print()
        {
            Console.WriteLine($"The name {name}\n Id {id}");
        }
    }
}
