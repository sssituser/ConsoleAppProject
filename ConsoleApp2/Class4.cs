using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class4
    {
        static void Main (string[] args)
        {
            Console.WriteLine("Memory  Occupied By Byte");
            Console.WriteLine(sizeof(byte));

            Console.WriteLine("Memory  Occupied By sByte");
            Console.WriteLine(sizeof(sbyte));

            Console.WriteLine("Memory  Occupied By Short");
            Console.WriteLine(sizeof(short));

            Console.WriteLine("Memory  Occupied By int");
            Console.WriteLine(sizeof(int));

            Console.WriteLine("Memory  Occupied By long");
            Console.WriteLine(sizeof(long));
        }
    }
}
