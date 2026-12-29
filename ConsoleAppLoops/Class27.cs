using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    /*Create a Console Application which generate the number in the reverse order
     * num = 5       5 4 3 2 1
     * num = 10      10 9 8 7 6 5 4 3 2 1
     */
    internal class Class27
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine()); // num = 5
            for(int start = num; start >= 1; start--) // start = 0 0>=1-F
            {
                Console.WriteLine(start); // 5 4 3 2 1
            }
        }
    }
}
