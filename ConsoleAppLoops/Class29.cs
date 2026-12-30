using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class29
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            for (int start = 1; start <= num; start++) // start = 2 2<=3-T
            {
                
                Console.WriteLine("------------------");
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{start}  x   {i}  = {start*i}");
                }
                Console.WriteLine("------------------");
            }
        }
    }
}
