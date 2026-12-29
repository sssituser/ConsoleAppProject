using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{

    // Create a Console Application which reads an Integer and Genreate the numbers from 1
    // to given number.
    // Input num = 5    ouput : 1 2 3 4 5
    internal class Class22
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());// num = 5

            for(int start = 1; start <= num; start++)
            {
                Console.WriteLine(start); // 1 2 3 4 5
            }

        }
    }
}
