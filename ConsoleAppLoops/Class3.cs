using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class3
    { // num = 10   3 6 9 12 ..30
        static void Main (string[] args)
        {
            int num = 10;
            int start = 1;
            int end = num;
            do // 1<=10-T 2<=10 3<=10 4<=10 10<=10 11<=10
            {
                Console.WriteLine(start * 3); // 3 6 9  30
                start++; // start = 2 3 4  10 11
            } while (start <= end);
        }
    }
}
