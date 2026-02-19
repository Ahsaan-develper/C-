using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS15
{
    class Complex
    {
        private int real;
        private int imaginary;
        public Complex(int real, int imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }
        public override string ToString()
        {
            return string.Format($"Real : {real} Imaginary : {imaginary} ");
        }
        public static Complex operator +(Complex c1, Complex c2)
        {
            return new Complex(c1.real + c2.real, c1.imaginary + c2.imaginary);
        }
        public static Complex operator -(Complex c1, Complex c2)
        {
            return new Complex(c1.real - c2.real, c1.imaginary - c2.imaginary);
        }
        public static bool operator <(Complex c1, Complex c2)
        {
            if (c1.real < c2.real && c1.imaginary < c2.imaginary) {
                return true;
            } else {
                return false;
            }
        }
        public static bool operator >(Complex c1, Complex c2)
        {
            if (c1.real > c2.real && c1.imaginary > c2.imaginary)
            {
                return true;
            }
            else {
                return false;
            }
        }
        public static bool operator ==(Complex c1, Complex c2)
        {
            if (c1.real == c2.real && c1.imaginary == c2.imaginary)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool operator !=(Complex c1, Complex c2)
        {
            if (c1.real != c2.real && c1.imaginary != c2.imaginary)
            {
                return true;
            }
            else {
                return false;
            }
        }
        public static bool operator <=(Complex c1, Complex c2){
            if (c1.real<= c2.real && c1.imaginary <= c2.imaginary)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool operator >=(Complex c1 , Complex c2)
        {
            if (c1.real >= c2.real && c1.imaginary >= c2.imaginary)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static Complex operator + (Complex c1 , int number)
        {
            return new Complex(c1.real + number, c1.imaginary);
        }
        public static Complex operator -(Complex c1, int number)
        {
            return new Complex(c1.real - number, c1.imaginary);
        }
        public static Complex operator ++(Complex c1)
        {
            return new Complex(c1.real +1, c1.imaginary);
        }
    }
}
