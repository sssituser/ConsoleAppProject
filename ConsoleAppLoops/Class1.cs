using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            int start = 1;
            int end = num;

           while(start <= end) // 1<5-T 2<5-T 3<5-T 4<5 5<=5 6<=5-F
            {
                Console.WriteLine(start); // 1 2 3 4 5
                start++; // start = 6
            }


        }
    }
}
