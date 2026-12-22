using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    //DigitCount of a given number
    internal class Class10
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number  : ");
            int num = int.Parse(Console.ReadLine());
            int count = 0;
            while (num != 0) // 567!=0 -T 56!=0 - T 5!=0-T 0!=0
            {
                int digit = num % 10; // d = 567%10 d = 7 d = 56%10 d = 6  d = 5%10 d = 5
                count++; // count = 3
                num = num / 10; // num = 567/10 num = 56/10 num = 5/10 num = 0
            }
            Console.WriteLine($"Digit Count  is : {count}");
        }
    }
}
