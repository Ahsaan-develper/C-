using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORM_WITH_INHERITENCE
{
    class Patient
    {
        public string name { get; set; }
        public Patient(string name)
        {
            this.name = name;
        }
    }
}
