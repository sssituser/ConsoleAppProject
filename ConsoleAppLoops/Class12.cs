using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class12
    {
        // Create a Console Application which find the Avg of the digits of a given number ?
        // num = 456   Avg = sumofdigits/countofthedigits
        static void Main (string[] args)
        {
            int num = 456;
            int copy = num;
            int sum = 0;
            int count = 0;
            while (num > 0)
            {
                int digit = num % 10;
                Console.WriteLine(digit);
                sum = sum + digit;
                count++;
                num=num/10;
            }
            Console.WriteLine($"{copy} Average of the digits is : {sum/count}");

        }
    }
}
