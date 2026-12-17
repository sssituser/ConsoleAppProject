using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class25
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Temparature : ");
            int temp = int.Parse(Console.ReadLine()); 
            if (temp > 27) 
            {
                if (temp == 28) 
                {
                    Console.WriteLine("Temparature is normal");
                }
                else
                {
                    Console.WriteLine("Temparature is Hot");
                }

            }
            else
            {
                Console.WriteLine("Temparature is Cool");
            }
        }
    }
}
