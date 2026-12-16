using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class17
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Age : ");
            int age =  int.Parse(Console.ReadLine()); // 25

            if (age < 18) // 25<18 -F
            {
                Console.WriteLine("You are Minor You can't vote");
            }

            if (age > 17) // 25>17-T
            {
                Console.WriteLine("You are Major You Can Vote");
            }

            if (age > 20) // 25>20
            {
                Console.WriteLine("You are Eleigible for Marriage");
            }



        }
    }
}
