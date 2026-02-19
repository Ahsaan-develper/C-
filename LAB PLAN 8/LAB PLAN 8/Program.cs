using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_PLAN_8
{
    class Program
    {
        static void Main(string[] args)
        {
            //    Subject s1 = new Subject("COC1010", "OOPS");
            //    Subject s2 = new Subject("COC1011", "Database");
            //    Subject s3 = new Subject("COC1012", "State");
            //    Teacher T = new Teacher("Sir Shahid ");
            //    T.enrolled.Add(s1);
            //    T.enrolled.Add(s2);
            //    T.enrolled.Add(s3);
            //    T.displaySubjects();
            //Patient p1 = new Patient("Hira", "012345");
            //Patient p2 = new Patient("Ali", "83678");
            //Patient p3= new Patient("Rana", "7263948");
            //Patient p4= new Patient("Habib", "8236829");

            //Doctors d = new Doctors("Ahsaan Ali", "COC234");
            //d.checkPatient.Add(p1);
            //d.checkPatient.Add(p2);
            //d.checkPatient.Add(p3);
            //d.checkPatient.Add(p4);
            //d.patientInfo();
            //Professors p1 = new Professors("COC-1223", "Ahsaan Ali", "OOPS");
            //Professors p2 = new Professors("GJGH-2679", "Ali", "Database");
            //Professors p3 = new Professors("GHK-3674", "Rana ", "State");

            //Department d = new Department("Computer Scinence");
            //d.professorsList.Add(p1);
            //d.professorsList.Add(p2);
            //d.professorsList.Add(p3);
            //d.showProDerails();
            //Student s1 = new Student("Ali","1130");

            //Student s2= new Student("Rana", "1120");
            //Student s3 = new Student("Habib", "1154");
            //Student s4 = new Student("Ahsaan", "1127");

            //Course c1 = new Course("OOPS", "yud-1234");
            //c1.studentsList.Add(s1);
            //c1.studentsList.Add(s2);
            //c1.studentsList.Add(s3);
            //c1.studentsList.Add(s4);
            //c1.studentInfo();
            //Course c2 = new Course("Database", "gdjh-124");
            //Course c3 = new Course("State", "guiui-1356");
            //Course c4 = new Course("DLD", "ghj-1234");

            //s1.courseList.Add(c1);
            //s1.courseList.Add(c2);
            //s1.courseList.Add(c3);
            //s1.courseList.Add(c4);
            //s1.courseInfo();

            //Professor p = new Professor("Sir Shahid ", "COC-10101");
            //p.listofCourse.Add(c1);
            //p.listofCourse.Add(c2);
            //p.listofCourse.Add(c3);
            //p.listofCourse.Add(c4);

            //p.course();
            //Professor p2 = new Professor("Ahsaan ", "fdhg-1245");
            //Console.WriteLine(p2);
            //p2.procourse(c1);

            Product p1 = new Product("Laptop", "1", 1000);
            Product p2= new Product("Mobile", "1", 500);
            Product p3= new Product("Tab", "1", 600);

            Order o = new Order("1", "10-April");
            o.productList.Add(p1);
            o.productList.Add(p2);
            o.productList.Add(p3);
            o.productInfo();
            Order o1 = new Order("2", "11-April");
            Order o2 = new Order("3", "12-April");
            p1.orderList.Add(o);
            p1.orderList.Add(o1);
            p1.orderList.Add(o2);
            p1.orderInfo();

            Customer c = new Customer("12", "ali");
            c.orderList.Add(o);
            c.orderList.Add(o1);
            c.orderList.Add(o2);

            c.orderInfo();

        }
    }
}
