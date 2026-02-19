using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Patient
    {
        private string patientName;
        private string patientNo;
        public Patient(string patientName,string patientNo)
        {
            this.patientName = patientName;
            this.patientNo = patientNo;
        }
        public override string ToString()
        {
            return string.Format($"{patientName} - {patientNo}");
        }
    }
}
