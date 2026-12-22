using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class13
    {
        static void Main (string[] args)
        {
            int num = 456;
            int mul = 1;
            while (num > 0)
            {
                int digit = num % 10;
                mul = mul * digit;
                num = num / 10;
            }
            Console.WriteLine($"Multipilcatio of the digits is : {mul}");

        }
    }
}
