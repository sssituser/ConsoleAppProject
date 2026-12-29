using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    /*
     Create a console Application which generates even number for the given num ;
     num = 10               2 4 6 8 10 12 14 16 18 20
     num = 20               2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34 ... 40
     */
    internal class Class25
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            for (int start = 1; start <= num; start++)
            {
                Console.WriteLine(2*start);
            }
        }
    }
}
