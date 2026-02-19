using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLAN5
{
    class TemperatureConverter
    {
        private string temp_scale;
        public void calsiustoFahrn(double c)
        {
            Console.WriteLine($"Calcius to fahrn :{(c * 1.8) + 32}") ;
        }
        public void fahrntoCalcius(double f)
        {
           Console.WriteLine($"Fahrn to Calcius :{ (f - 32) * 0.5555}") ;
        }
        public TemperatureConverter()
        {
            temp_scale = "calcius";
        }
        public void convert(double temp)
        {
            if (temp_scale == "calcius")
            {
                calsiustoFahrn(temp);
            }
            else
            {
                fahrntoCalcius(temp);
            }
        }
    }
}
