using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Customer
    {
        private string customerName;
        private string customerId;
        public List<Order> orderList = new List<Order>();
        public Customer(string customerId, string customerName)
        {
            this.customerId = customerId;
            this.customerName = customerName;
        }
        public override string ToString()
        {
            return string.Format($"{customerName} \t {customerId}");
        }
        public void orderInfo()
        {
            Console.WriteLine($"The customer {customerName} have id {customerId}");
            Console.WriteLine("--------------------------------------------------");
            foreach(Order data in orderList)
            {
                Console.WriteLine($"{data}");
            }
        }
    }
}
