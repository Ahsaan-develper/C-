using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Department
    {
        private string deptName;
        public Department(string deptName)
        {
            this.deptName = deptName;
        }
        public override string ToString()
        {
            return string.Format($"The department name : {deptName}");
        }
    }
}
