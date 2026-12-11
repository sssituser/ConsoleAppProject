using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class2
    {
        static void Main (string[] args)
        {
            int num1 = 5;
            int num2 = 2;
            Console.WriteLine($"num1 = {num1} num2 = {num2}");
            Console.WriteLine(num1 + num2); // 7
            Console.WriteLine(num1 > num2); // True
            Console.WriteLine(num1 >= num2); // True
            Console.WriteLine(num1 < num2); // False
            Console.WriteLine(num1 <= num2); // False
            Console.WriteLine(num1 == num2); // False
            Console.WriteLine(num1 != num2); // True

            Console.WriteLine($"{num1} > {num2} : {num1 > num2}");
            Console.WriteLine($"{num1} < {num2} : {num1 < num2}");
            Console.WriteLine($"{num1} <= {num2} : {num1 <= num2}");
            Console.WriteLine($"{num1} >= {num2} : {num1 >= num2}");
            Console.WriteLine($"{num1} == {num2} : {num1 == num2}");
            Console.WriteLine($"{num1} != {num2} : {num1 != num2}");

        }
    }
}
