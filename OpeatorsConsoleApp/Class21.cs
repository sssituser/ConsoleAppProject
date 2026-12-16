using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class21
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Subject 1 Marks : ");
            int sub1 = int.Parse(Console.ReadLine()); // sub1 = 34

            Console.Write("Enter Subject 2 Marks : ");
            int sub2 = int.Parse(Console.ReadLine()); // sub2 = 50

            Console.Write("Enter Subject 3 Marks : ");
            int sub3 = int.Parse(Console.ReadLine()); // sub3 = 60

            if (sub1 < 35 || sub2 < 35 || sub3 < 35) // 34<35  - F 50<35 - F  60<35-F
            {
                Console.WriteLine("Student Failed");
            }
            else
            {
                Console.WriteLine("Student Passed");
            }
        }
    }
}
