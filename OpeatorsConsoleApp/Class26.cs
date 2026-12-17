using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class26
    {
        static void Main (string[] args)
        {
            Console.Write("Enter subject - 1 Marks : ");
            int sub1 = int.Parse(Console.ReadLine());

            Console.Write("Enter subject - 2 Marks : ");
            int sub2 = int.Parse(Console.ReadLine());


            Console.Write("Enter subject - 1 Marks : ");
            int sub3 = int.Parse(Console.ReadLine());

            int per = (sub1 + sub2 + sub3) / 3;

            if(sub1<35 || sub2 < 35 || sub3 < 35) //35 35 35
            {
                Console.WriteLine("Student Failed");
            }else if (per >= 75)
            {
                Console.WriteLine("Passed In A Grade");
            }else if (per >= 65)
            {
                Console.WriteLine("Passed In B Grade");
            }else if(per >= 55)
            {
                Console.WriteLine("Passed In C Grade");
            }else
            {
                Console.WriteLine("Passed In D Grade");
            }
            

        }
    }
}
