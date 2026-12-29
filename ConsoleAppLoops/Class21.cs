using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class21
    {
        static void Main (string[] args)
        {
            Console.Write("Enter boolean value : ");
            bool bl = bool.Parse (Console.ReadLine());
           

            do
            {
                Console.WriteLine("Hi Iam In do-while loop");
            } while (bl);
        }
    }
}
