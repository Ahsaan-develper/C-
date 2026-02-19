using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS11
{
    class GARDEN:recte1,Interface2
    {
        public GARDEN(int len,int wid):base(len,wid)
        {

        }
        public override int calArea()
        {
            return len * wid;
        }
        public  void calCost(int area,int cost)
        {
            Console.WriteLine("Total Cost : " +(area * cost));
        }


    }
}
