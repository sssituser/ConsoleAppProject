using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    internal class Class14
    {
        static void Main (string[] args)
        {
            int num = 978;
            int max = num % 10; 

            while (num > 0) 
            {
                int digit = num % 10; 
                if (digit > max) 
                {
                    max = digit;
                }
               
                num = num / 10; 
            }
            Console.WriteLine($"Max digit is : {max}");

        }
    }
}
