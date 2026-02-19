using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Product
    {
        private string productName;
        private string productid;
        private int price;
        public List<Order> orderList = new List<Order>();
        public Product(string productName,string productid,int price)
        {
            this.productName = productName;
            this.productid = productid;
            this.price = price;
        }
        public override string ToString()
        {
            return string.Format($"{productName} \t {productid}");
        }
        public void orderInfo()
        {
            Console.WriteLine($"{productName} have id : {productid}  and have Total : ${price}");
            Console.WriteLine("--------------------------------------");
            foreach(Order data in orderList)
            {
                Console.WriteLine(data);
            }
        }
    }
}
