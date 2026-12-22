using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    // Sum of the digits 
    internal class Class11
    {
        static void Main (string[] args)
        {
            int num = 123;
            int copy = num;
            int sum = 0;
            while(num != 0) 
            {
                int digit = num % 10; 
                sum = sum + digit; // sum = 6
                num = num / 10;// num = 123/10 num = 12/10 num = 1/10 num = 0
            }
            Console.WriteLine($"{copy} Sum of the digits is : {sum}");
        }
    }
}
