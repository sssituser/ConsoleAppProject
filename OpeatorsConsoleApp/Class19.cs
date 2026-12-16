using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class19
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Age : ");
            int age = int.Parse(Console.ReadLine()); // age = 20
            if (age > 17) // 17>17-F
            {
                Console.WriteLine("You are Major You Can Vote");
            }
            else
            {
                Console.WriteLine("Your Minor You can't Vote");
            }
        }
    }
}
