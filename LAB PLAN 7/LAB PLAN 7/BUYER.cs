using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class BUYER : USER
    {
        public List<string> cart { get; set; }
        public BUYER(string username, string email) : base(username, email)
        {
            cart = new List<string>();
        }
        public override void getUserDetails()
        {
            base.getUserDetails();
            Console.Write("Product for buy " + (cart.Count>0?string.Join(", ",cart) : "No item place in cart"));
        }
    }
}