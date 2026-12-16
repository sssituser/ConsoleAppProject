using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class18
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Subject - 1 Marks : ");
            int s1 = int.Parse(Console.ReadLine()); // 102

            if(s1<0 || s1 > 100) //
            {
                Console.WriteLine("Invalid Marks");
            }
            if(s1>=0 && s1 <= 100)
            {
                Console.WriteLine("Entered Marks are Valid");
            }


        }
    }
}
