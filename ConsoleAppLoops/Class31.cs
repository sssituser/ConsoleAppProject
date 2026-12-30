using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class31
    {
        static void Main (string[] args)
        {
            int num = 5;
            for(int i = 1; i <= num; i++)  // i = 1 i = 2
            {
               
                for(int j = 1; j <= i; j++)  
                {
                    Console.Write($"{i}  "); 
                }
                Console.WriteLine();
            }

        }
    }
}
