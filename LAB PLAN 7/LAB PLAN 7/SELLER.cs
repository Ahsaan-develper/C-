using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class SELLER : USER
    {
        public List<string> sell { get; set; }
        public SELLER(string username,string email):base(username,email)
        {
            sell = new List<string>();
        }
        public void getuserDetails()
        {
            base.getUserDetails();
            Console.WriteLine("\nProduct for sell" + (sell.Count > 0 ? string.Join(", ", sell) : "No item is available for sell"));
        }
    }
}