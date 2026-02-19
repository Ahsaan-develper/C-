using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORM_WITH_INHERITENCE
{
    class Employee
    {
        public string id { get; set; }
        public string name { get; set; }
        public Employee(string id , string name)
        {
            this.id = id;
            this.name = name;
        }

    }
}
