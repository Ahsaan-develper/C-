using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Doctors
    {
        private string drName;
        private string drCode;
        public List<Patient> checkPatient = new List<Patient>();
        public Doctors(string drName,string drCode)
        {
            this.drName = drName;
            this.drCode = drCode;
        }
        public void patientInfo()
        {
            Console.WriteLine($"{drCode}- {drName}");
            Console.WriteLine("----------------------");
            foreach(Patient data in checkPatient)
            {
                Console.WriteLine(data);
            }
        }
    }
}
