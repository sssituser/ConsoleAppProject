using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class4
    {
        // num = 5   ouput : 5 4 3 2 1
        static void Main (string[] args)
        {
            int start = 10;
            int end = 1;
            do // 5>=1-T 4>=1 3>=1 2>=1 1>=1 0>=1-F
            {
                Console.WriteLine(start); // 5 4 3 2 1
                start--; // start =4 3 2 1 0
            } while (start >= end);
        }
    }
}
