using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class6
    {
        static void Main (string[] args)
        {
            int num = 5;
            int start = 1;
            int end = num;
            int mul = 1;
            while (start <= end) // 1<=5-T 2<=5 3<=5 4<=5 5<=5-T
            {
                Console.WriteLine(start); // 1 2  3 4 5
                mul = mul * start; // Mul = 6 Mul =24 Mul = 120
                start++; // start = 2,3,4,5
               
            }
            Console.WriteLine($"factorial of {num} is : {mul}"); // Mul = 1 , Mult = 2 Mul = 6 Mul = 24 Mul = 120
        }
    }
}
