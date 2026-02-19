using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Program
    {
        static void Main(string[] args)
        {
            //Class1 c = new Class1("ahsan", 25);
            //c.print();
            //c.age = 20;
            //c.print();
            //Class2 c2 = new Class2("gouku", 5);
            //c2.Age = 30;
            //Console.WriteLine($"{c2.get()}");
            //c2.Age = 5;
            //Console.WriteLine($"{c2.get()}");
            //Class3 originol= new Class3("Ahsaam Ali", 20);
            //Class3 copy = originol;
            //copy.name = "goku";
            //Console.WriteLine("Originol");
            //originol.print();
            //Console.WriteLine("copy");
            ////copy.name = "goku";
            //copy.print();
            //Class3 originol = new Class3("Ahsaam Ali", 20);
            //Class3 copy = new Class3(originol);
            //copy.name = "soku";
            //Console.WriteLine("Originol");
            //originol.print();
            //Console.WriteLine("copy");
            ////copy.name = "goku";
            //copy.print();
            Class4.nextID = 100;
            //Class4 c = new Class4("ahsan");
            //Class4 c1 = new Class4("ahsan");
            //Class4 c2 = new Class4("ahsan");
            //c.print();
            //c1.print();
            //c2.print();
            //Class5 c = new Class5(5);
            //Console.WriteLine(Class5.get());
            //Class5.set(3);
            //Console.WriteLine(Class5.get());
            //Class6 c = new Class6();
            //Class6.print();
            //Class6.Bonus = 5;
            //Class6.print();
            Class4[] arr = new Class4[3];
            arr[0] = new Class4("ahsan");
           arr[1] = new Class4("ahsan");
             arr[2] = new Class4("ahsan");
            foreach(Class4 details in arr)
            {
                details.print();
            }
        }
    }
}
