using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    /*Minor
     * 
     * age = 18
     * 
     * 
     */
    internal class Class24
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Age : ");
            int age = int.Parse(Console.ReadLine());  

            if (age > 17) 
            {
                if (age < 21) 
                {
                    Console.WriteLine("You are Major You Can Vote");
                }
                else
                {
                    Console.WriteLine("You are Major You can Vote , You are Eligble for Marriage");
                }
            }
            else
            {
                Console.WriteLine("You are Minor");
            }
        }
    }
}
