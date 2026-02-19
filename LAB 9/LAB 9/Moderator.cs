using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Moderator
    {
        public string empID;
        public Moderator(string empID)
        {
            this.empID = empID;
        }
        
        public override string ToString()
        {
            return string.Format($"The  ID : {empID}");
        }
    }
}
