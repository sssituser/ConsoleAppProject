using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{
    /*
     * Create Console Appication which generate the factors of 
     * a given number ?
     * 
     * num = 12%6 => 0
     * 1 2 3 4 6 12
     * factor :  y is a factor for x if x%y==0 y is a factor for x
     * 
     * Prime : if any number has 2 factors then the number is Prime
     * 
     * 
     * Perfect number : num = 6          1+ 2+ 3=>6
     */
    internal class Class19
    {
        static void Main (string[] args)
        {
            Console.Write("Enter  a number : ");
            int num = int.Parse(Console.ReadLine());
            int factor = 1;
            int count = 0;
            int sum = 0;
            while (factor <= num) // travelling fro 1 to given number
            {
                if(num % factor == 0) // checking the factors
                {
                    Console.WriteLine(factor);
                    count++;
                    sum = sum + factor;
                   
                }
                factor++;
            }
            Console.WriteLine($"{num} has {count} factors");
            Console.WriteLine($"{num} factors sum is {sum}" );
            if (count == 2)
            {
                Console.WriteLine($"{num} is Prime Number");
            }
            else
            {
                Console.WriteLine($"{num} is not a Prime number");
            }
            sum = sum - num;
            if (sum == num)
            {
                Console.WriteLine($"{num} is Perfect number ");
            }
            else
            {
                Console.WriteLine($"{num} is not a Perfect number");
            }
        }
    }
}
