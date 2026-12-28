using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class20
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine()); // num = 145
            int copy = num;
            int sum = 0;
            while (num > 0) //14>0-T
            {
                int digit = num % 10; // digit = 4
               
                int start = 1;
                int fact = 1;
                while (start <= digit) 
                {
                    fact = fact * start;
                    start++; 
                }
                num = num / 10;

                sum = sum + fact;
            }
            if (copy == sum)
            {
                Console.WriteLine($"{copy} is a Strong number");
            }
            else
            {
                Console.WriteLine($"{copy} is not a Strong number");
            }
        }
    }
}
