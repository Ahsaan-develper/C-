using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FORM_WITH_INHERITENCE
{
    class Doctor:Employee
    {
        private string spec;
        private List<Patient> pList = new List<Patient>();
        public Doctor(string spec,string id, string name) : base(id, name)
        {
            this.spec = spec;
        }
        public string Spec
        {
            get { return spec; }
        }
        public void assignPatient(Patient p)
        {
            pList.Add(p);
        }

    }
}
