using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class23
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine()); // num = 100
            if (num > 0) // 100>0-T
            {
                if (num < 10) // 100<10-F
                {
                    Console.WriteLine($"{num} is +ve and Single Digit");
                }
                else
                {
                    Console.WriteLine($"{num} is +ve but not a Single digit");
                }
            }
            else
            {
                Console.WriteLine("Num may be zero or -ve");
            }
        }
    }
}
