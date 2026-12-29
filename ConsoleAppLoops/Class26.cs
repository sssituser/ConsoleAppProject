using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    /*
     * Create Console Application which generates odd number for the given range
     * num = 10    1,3,5,7,9,11,13,15,17,19
     * num = 20
     */
    internal class Class26
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number  : ");
            int num = int.Parse(Console.ReadLine());
            for(int start = 1; start <= num; start++)
            {
                Console.WriteLine(2*start-1);
            }
        }
    }
}
