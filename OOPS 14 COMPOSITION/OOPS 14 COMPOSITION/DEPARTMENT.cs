using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_14_COMPOSITION
{
    class DEPARTMENT
    {
        private string deptName;
        public DEPARTMENT(string deptName)
        {
            this.deptName = deptName;
        }
        public override string ToString()
        {
            return string.Format($"The name : {deptName}");
        }
    }
}
