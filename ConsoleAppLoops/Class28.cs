using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{

    // num = 5   1 2 3 4 5
    internal class Class28
    {
        static void Main (string[] args)
        {

            int start = 1;
            Console.Write("Enter a number : "); // num = 5
            int num = int.Parse(Console.ReadLine());
            do
            {
                Console.WriteLine(start); // 1 2 3 4 5
                start++; // start = 6
            } while (start <= num); //6<=5-F
        }
    }
}
