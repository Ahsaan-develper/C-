using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    abstract class BIKE
    {
        protected string companyName;
        protected string model;
        protected string engineSize;
        protected int price;
        public BIKE(string companyName,string model,string engineSize,int price)
        {
            this.companyName = companyName;
            this.model = model;
            this.engineSize = engineSize;
            this.price = price;
        }
        public abstract void print();
        public abstract void addNew();
    }
}
