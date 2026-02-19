using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_7
{
    class Program
    {
        static void Main(string[] args)
        {
            //EMPLOYEE[] arr = new EMPLOYEE[3];
            //arr[0] = new EMPLOYEE("123", "Ahsaan Ali", 1000, 5);
            //arr[1] = new FULLTIMEEMPLOYEE("123", "Ali", 1000, 5);
            //arr[2] = new PARTTIMEEMPLOYEE("123", " habib", 500, 5);

            //foreach (EMPLOYEE detail in arr)
            //{
            //    detail.caculateSalary();
            //}
            //List<EMPLOYEE> details = new List<EMPLOYEE>();
            //details.Add(new EMPLOYEE("1001", "Ali", 1000, 5));
            //details.Add(new FULLTIMEEMPLOYEE("!009", "Ghulam", 1000, 5));
            //details.Add(new FULLTIMEEMPLOYEE("!009", "ali", 1000, 5));
            //foreach(var print in details)
            //{
            //    Console.WriteLine("List --------------------------------");
            //    print.caculateSalary();
            //}
            //BUYER buyer = new BUYER("ahsan", "@gmail");
            //buyer.cart.Add("Car");
            //buyer.cart.Add("phone");
            //SELLER seller = new SELLER("ali", "@gmaiil.com");
            //seller.sell.Add("plan");
            //seller.sell.Add("daimond");
            //List<USER> user = new List<USER> { buyer, seller };
            //foreach(USER data in user)
            //{
            //    data.getUserDetails();
            //}
            List<BOOK> book = new List<BOOK>();
            book.Add(new BOOK("1234", "Fatima ", "hira"));
            book.Add(new EBOOK("1223", "4567","ahsan", "ahsan"));
            book.Add(new PRINTBOOK("1223", "4567", "manga", "gok"));
            book.Add(new RBOOK("computer scine","1223", "4567", "ben 10", "classic"));
            foreach(BOOK data in book)
            {
                data.displayInfo();
            }
        }
      }
    }

