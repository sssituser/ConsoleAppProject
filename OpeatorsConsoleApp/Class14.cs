using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class14
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a string  : ");
            string s = Console.ReadLine();

            Console.Write("Enter Integer : ");
            int i = int.Parse(Console.ReadLine());

            Console.Write("Enter float : ");
            float f = float.Parse(Console.ReadLine());

            Console.Write("Enter double : ");
            double d = double.Parse(Console.ReadLine());

            Console.Write("Enter boolean value  : ");
            bool bl = bool.Parse(Console.ReadLine());

            Console.Write("Enter byte value  : ");
            byte b = byte.Parse(Console.ReadLine());

            Console.Write("Enter Long value : ");
            long l = long.Parse(Console.ReadLine());

            Console.WriteLine("=======Entered values  are=========");
            Console.WriteLine($"{i}   {f}   {d}   {bl}   {b}  {l}");
        }
    }
}
