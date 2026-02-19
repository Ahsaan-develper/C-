using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAPER
{
    class Class2
    {
        private string name;
        private int age;
        public Class2(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        public int Age {
            get { return age; }
            set { 
                if (value >10&&value <20)
                {
                    Console.WriteLine("You are eligible ");
                    age = value;
                }
                else
                {
                    age = 0;
                }
            }
        }
        public int get()
        {
            return age;
        }

    }

    }
