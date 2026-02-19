using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Order
    {
        private string orderid;
        private string orderDate;
        public List<Product> productList = new List<Product>();
        public Order(string orderid,string orderDate)
        {
            this.orderid = orderid;
            this.orderDate = orderDate;
        }
        public override string ToString()
        {
            return string.Format($"{orderid} have {orderDate}");
        }
        public void productInfo()
        {
            Console.WriteLine($"Order id {orderid} and order date {orderDate}");
            Console.WriteLine("-----------------------------------------------");
            foreach(Product data in productList)
            {
                Console.WriteLine(data);
            }
        }
    }
}
