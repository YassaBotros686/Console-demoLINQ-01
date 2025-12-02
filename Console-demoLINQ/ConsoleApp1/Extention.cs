using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal static class Extention
    {
        //علشان الميثود تبقي extentin must class static and parmater must with this
        public static int ReverceNumber(this int number)
        {
            int remind;
            int revernumber = 0;
                while (number != 0)
            {
                remind = number % 10;
                revernumber = revernumber * 10 + remind;
                number = number / 10;


            }return revernumber;

        }
    }
}
