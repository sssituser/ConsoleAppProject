using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class30
    {
        static void Main (string[] args)
        {
            for(int h = 0; h <= 1; h++)  
            {
                for(int m = 0; m <= 59; m++) 
                {
                    for(int s = 0; s <= 59; s++) 
                    {
                        Console.WriteLine($"{h}:{m}:{s}");
                    }
                }
            }
        }
    }
}
