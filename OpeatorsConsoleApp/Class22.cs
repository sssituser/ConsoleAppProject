using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class22
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0) //   4%2 => 0
            {
                Console.WriteLine($"{num} is an Even");
            }
            else
            {
                Console.WriteLine($"{num} is an Odd");
            }

        }
    }
}
