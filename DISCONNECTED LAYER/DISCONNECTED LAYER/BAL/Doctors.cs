using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DISCONNECTED_LAYER.BAL
{
    class Doctors
    {
        public int Doct_id { get; set; }
        public string Doc_Name { get; set; }
        public int Hospital_id { get; set; }
        public Doctors(int Doct_id,string Doc_Name,int Hospital_id)
        {
            this.Doct_id = Doct_id;
            this.Doc_Name = Doc_Name;
            this.Hospital_id = Hospital_id;
        }
    }
}
