using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LAB_PLAN_7
{
    public class USER
    {
        public string username { get; set; }
        public string email { get; set; }
        public USER(string username,string email)
        {
            this.username = username;
            this.email = email;
        }

        public virtual void getUserDetails()
        {
            Console.WriteLine($"The username : {username} \n The email : {email}");
        }
    }
}