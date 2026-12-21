using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class5
    {
        static void Main (string[] args)
        {
            int num = 7;
            int start = 1;
            int end = 10;
            while (start <= end)
            {
                Console.WriteLine($"{num}  x  {start}   =   {num*start}");
                start++;
            }
        }
    }
}
