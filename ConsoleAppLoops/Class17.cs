using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{

    // 153       => 1 pow 3 + 5 pow 3 + 3 pow 3 => 1+125+27 => 153
    // 1634      => 1 pow 4 + 6 pow 4 + 3 pow 4+ 4 pow 4 = > 1634
    // count of the digits (power)
    // separate digit and find the power value
    // sum of the power values
    // compare sum of the power values give number if they are equal then it i armstrong
    internal class Class17
    {
        static void Main (string[] args)
        {
            Console.Write("Enter a number : ");
            int num = int.Parse(Console.ReadLine());
            int count = 0;
            int sum = 0;
            int copy = num;
            while (num > 0) 
            {

                int digit = num % 10; 
                count++; 
                num = num / 10;
            }
            num = copy;
            while (num > 0) 
            {
                int digit = num % 10; 
                int start = 1;
                int pval = 1;
                while (start <= count) 
                {
                    pval = pval * digit; 
                    start++;
                }
                sum = sum + pval;  
                num = num / 10; 
            }
            if (copy == sum)
            {
                Console.WriteLine($"{copy} is An Armstrong numbr");
            }
            else
            {
                Console.WriteLine($"{copy} is not An Armstrong number");
            }
        }
    }
}
