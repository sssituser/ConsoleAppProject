using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class9
    {
        static void Main (string[] args)
        {
            int num = 10;
            Console.WriteLine($"num = {num--}"); // num = 10
            Console.WriteLine($"num = {num}"); // num =  9
        }
    }
}
