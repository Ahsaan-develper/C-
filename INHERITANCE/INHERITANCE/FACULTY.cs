using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INHERITANCE
{
    class FACULTY : EMPLOYEE
    {
        private string qual;
        public void setData(int id,string name,int salery,string des, string qual)
        {
            base.setData(id, name, salery, des);
            this.qual = qual;
        }
        public void print()
        {
            base.print();
            Console.WriteLine($"Qualification : {qual}");
        }
    }
}
