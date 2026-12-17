using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class27
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            if (num == 0)
            {
                Console.WriteLine("ZERO");
            }else if (num == 1)
            {
                Console.WriteLine("One");
            }else if (num == 2)
            {
                Console.WriteLine("Two");
            }else if (num == 3)
            {
                Console.WriteLine("Three");
            }
            else
            {
                Console.WriteLine("Entred number is other than 0,1,2,3");
            }
        }
    }
}
