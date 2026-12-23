using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{

    // Write a program to find the power value of the given base value and power
    //  b = 5 power = 2    result = 5 squrae is 25
    //  b = 4 power = 3    result = 4 pow 3 is 64
    //  b = 2 power = 5    
    internal class Class18
    {
        static void Main (string[] args)
        {
            Console.Write("Enter base value : ");
            int bas = int.Parse(Console.ReadLine());

            Console.Write("Enter power : ");
            int power = int.Parse(Console.ReadLine());
            int start = 1;
            int pval = 1;
            while (start <= power)
            {
                pval = pval * bas;
                start++;
            }
            Console.WriteLine($"{bas} to power of {power} is {pval}");

        }
    }
}
