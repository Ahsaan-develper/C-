using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS12ASSOCIATION
{
    class Program
    {
        static void Main(string[] args)
        {
            //STUDENT s1 = new STUDENT("Ahsaan Ali", "NTU-CS-FL-1127");
            //STUDENT s2 = new STUDENT("Hafiz", "NTU-CS-FL-1157");
            //STUDENT s3 = new STUDENT("Arslan ", "NTU-CS-FL-1135");

            COURSE oop = new COURSE("COC2071", "OOPS");
            COURSE oop1 = new COURSE("COC2090", "Database");
            STUDENT s=new STUDENT("Ahsaan Ali", "NTU-CS-FL-1127");
            s.Course.Add(oop);
            s.Course.Add(oop1);
            s.Courslist();
            //oop.enrolledStudents.Add(s1);
            //oop.enrolledStudents.Add(s2);
            //oop.enrolledStudents.Add(s3);
            //oop.courseInfo();

        }
    }
}
