using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Professors
    {
        private string proCode;
        private string proName;
        private string proSubj;
        public Professors(string proCode,string proName,string proSubj)
        {
            this.proCode = proCode;
            this.proName = proName;
            this.proSubj = proSubj;
        }
        public override string ToString()
        {
            return string.Format($"{proCode}-{proName}-{proSubj}");
        }
    }
}
