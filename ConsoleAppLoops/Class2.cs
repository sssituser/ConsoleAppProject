using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class2
    {// num = 20     2 4 6 8 10..20
        static void Main (string[] args)
        {
            int num = 20;
            int start = 2;
            int end = num;
            while (start<=end)// 2 <=20 4<=20
            {
                Console.WriteLine(start); //2 4
                start = start + 2; // start = 6
            }
        }
    }
}
