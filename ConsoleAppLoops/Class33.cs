using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class33
    {
        static void Main (string[] args)
        {
            for(int i = 65; i <= 90; i++)
            {
                Console.Write($"{(char)i}  ");
            }
            Console.WriteLine("\n");
            for (char i = 'A'; i <= 'Z'; i++)
            {
                Console.Write($"{i}  ");
            }
            Console.WriteLine("\n");
            for (char i = 'a'; i <= 'z'; i++)
            {
                Console.Write($"{i}  ");
            }
        }
    }
}
