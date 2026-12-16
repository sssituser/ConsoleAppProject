using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    /*Create a Console Application which reads three subject marks of a student
     * and check the student passed or failed 
     * >34 pass marks
     * <35 Fail
     */
    internal class Class20
    {
        static void Main (string[] args)
        {
            Console.Write("Enter Subject 1 Marks : ");
            int sub1 = int.Parse(Console.ReadLine()); // sub1 = 34

            Console.Write("Enter Subject 2 Marks : ");
            int sub2 = int.Parse(Console.ReadLine()); // sub2 = 50

            Console.Write("Enter Subject 3 Marks : ");
            int sub3 = int.Parse(Console.ReadLine()); // sub3 = 60


            if(sub1>34 && sub2>34 && sub3 > 34) // 34>34 - F  50>34 - T 60>34 - T
            {
                Console.WriteLine("Student Passed");
            }
            else
            {
                Console.WriteLine("Student Failed");
            }







        }
    }
}
