using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Program
    {
        static void Main (string[] args)
        {
            int num1 = 5;
            int num2 = 2;

            Console.WriteLine($"num1 = {num1} and num2 = {num2}");
            Console.WriteLine($"Sum : {num1 + num2}");
            Console.WriteLine($"Sub : {num1 - num2}");
            Console.WriteLine($"Mul : {num1 * num2}");
            Console.WriteLine($"Quo : {num1 / num2}");
            Console.WriteLine($"Rem : {num1 % num2}");

            Console.WriteLine($"sum : {num1+num2}  Sub : {num1-num2} Mul : {num1*num2}");

            Console.WriteLine($"{num1} + {num2} = {num1+num2}");
            Console.WriteLine($"{num1} - {num2} = {num1-num2}");
            Console.WriteLine($"{num1} * {num2} = {num1*num2}");
            Console.WriteLine($"{num1} / {num2} = {num1/num2}");
            Console.WriteLine($"{num1} % {num2} = {num1%num2}");
        
        }
    }
}
