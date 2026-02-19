using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_9
{
    class Program
    {
        public static void print(TICKET[] arr)
        {
            foreach(TICKET data in arr)
            {
                Console.WriteLine("--------------Ticket System----------");
                data.display();
            }
        }
        public static void print (LOANS[] arr)
        {
            foreach(LOANS data in arr)
            {
                Console.WriteLine("---------Loan System---------------");
                data.print();
            }
        }
        public static void printStudents(STUDENTS[] arr)
        {
            foreach(STUDENTS data in arr)
            {
                Console.WriteLine("-------Students data --------------");
                data.display();
            }

        }
        static void Main(string[] args)
        {

            //TICKET[] arr = new TICKET[2];
            //arr[0] = new CRICKETTICKET("Goku", 12, "12-April", "8:10AM");
            //arr[1] = new PLAYSTICKET("Ahsan Ali", "She", 123, "12-April", "8:10AM");
            //print(arr);
            //LOANS[] arr = new LOANS[2];
            //arr[0] = new HOMELOAN("fsd", "114", "123-123", "Ahsaan Ali ", 1, 10000);
            //arr[1] = new AUTOLOAN("Ahsan ", "frari", "123-123","Ahsaan Ali", 2, 10000);
            //print(arr);
            //STUDENTS[] arr = new STUDENTS[2];
            //arr[0] = new GRADUATEcs("fsd", "123-123", "Ahsaan Ali", "Aslam", "123");
            //arr[1] = new UNDERGRADUATE("BSSE", "123-123", "Ali", "RAZA", "1234");
            //printStudents(arr);
            List<BIKE> bike = new List<BIKE>();
            bike.Add(new REGULERBIKES("goku", "12", "12", 1000));
            bike.Add(new SPORTSBIKE("ahsan", "12", "12", 1000));
            bike.Add(new RACINGBIKE("ali", "12", "12", 1000));
            
            foreach(BIKE data in bike)
            {
                data.addNew();
                data.print();
            }
        }
    }
}
