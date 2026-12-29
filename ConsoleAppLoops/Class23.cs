using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    // Write a program to generate number from 1 to given number ?
    // num = 10    output : 1 3 5 7 9
    // num = 15    output : 1 3 5 7 9 11 13 15
    internal class Class23
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());// num = 10
            for (int start = 1; start <= num; start = start+ 2) // start = 11 11<=10 - F
            {
                Console.WriteLine(start); // 1 3 5 7  9
            }
        }
    }
}
