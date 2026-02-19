using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_9
{
    class Book
    {
        private string title;
        private string ISBM;
        public Book(string title,string ISBM)
        {
            this.title = title;
            this.ISBM = ISBM;
        }
        public override string ToString()
        {
            return string.Format($"The title : {title}  and IBSM : {ISBM}");
        }
    }
}
