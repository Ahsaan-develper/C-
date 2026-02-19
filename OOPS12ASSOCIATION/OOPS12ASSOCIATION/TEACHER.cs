using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS12ASSOCIATION
{
    class TEACHER
    {
        private String name;
        public TEACHER(string name)
        {
            this.name = name;
        }
        public void teach(STUDENT std)
        {
            Console.WriteLine($"{name } teaches {std.Name}");
        }
    }
}
