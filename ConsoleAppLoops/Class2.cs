using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class2
    {
        static void Main (string[] args)
        {
            int num = 20;
            int start = 2;
            int end = num;
            do
            {
                Console.WriteLine(start); //2 4
                start = start + 2; // start = 6
            } while (start <= end);
        }
    }
}
