using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class Student
    {
        private string name;
        private string id;
        private int[] marks;
        private int count;
        public Student(string name,string id)
        {
            this.name = name;
            this.id = id;
            marks = new int[10];
            count = 0;
        }
        public void addMarks(int grade)
        {
            if (grade < 0 && grade > 100)
            {
                Console.WriteLine("Enter grade between 0 to 100");
                return;
            }
            if (count < marks.Length)
            {
                marks[count] = grade;
                count++;
                Console.WriteLine($"Grade {grade} added successfully");
            }
            else
            {
                Console.WriteLine("No more grade can be added");
            }
        }
        public void avg()
        {
            double aver=0;
            if (count == 0)
            {
                return;
            }
            int sum = 0;
            for(int i = 0; i < count; i++)
            {
                sum += marks[i];
            }
            aver = sum / count;
            Console.WriteLine($"The avg is : {aver}");
        }
        public void info()
        {
            Console.WriteLine($"The name is {name}");
            Console.WriteLine($"The id is {id}");
            Console.WriteLine($"The marks : ");
            if (count == 0)
            {
                Console.WriteLine("No grade is present");
            }
            else
            {
                for(int i = 0; i < count; i++)
                {
                    Console.Write(marks[i] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
