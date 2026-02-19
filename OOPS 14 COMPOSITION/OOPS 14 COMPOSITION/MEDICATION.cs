using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_14_COMPOSITION
{
    class MEDICATION
    {
        private string name;
        private string capacity;
        public MEDICATION(string name,string capacity)
        {
            this.name = name;
            this.capacity = capacity;
        }
        public override string ToString()
        {
            return string.Format($"The name  : {name} capacity : {capacity}");
        }
    }
}
