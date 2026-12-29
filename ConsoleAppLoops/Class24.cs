using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{  /*
    * Create a console Application which generates even numbers from 2 to the given number.
    * num = 10          2 4 6 8 10
    */
    internal class Class24
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number  : ");
            int num = int.Parse(Console.ReadLine()); // num = 10

            for(int start = 2; start <= num; start += 2) // start = 10 10<=10-T
            {
                Console.WriteLine(start); // 2 4 6 8 10
            }
        }
    }
}
