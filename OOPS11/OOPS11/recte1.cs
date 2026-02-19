using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS11
{
    abstract class recte1
    {
        protected int len;
        protected int wid;
        public recte1(int len,int wid)
        {
            this.len = len;
            this.wid = wid;
        }
        public abstract int calArea();
    }
}
