using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class29
    {
        static void Main (string[] args)
        {
            Console.Write("Enter num1 : ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter num2 : ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write(" +   -  *  /  Div  Enter Your Choice : ");
            char cho =char.Parse(Console.ReadLine());
            switch (cho)
            {
                case '+':
                    Console.WriteLine($"Sum is : {num1 + num2}");
                    break;
                case '-':
                    Console.WriteLine($"Sub is : {num1 - num2}");
                    break;
                case '*':
                    Console.WriteLine($"Mul is : {num1 * num2}");
                    break;
                case '/':
                    Console.WriteLine($"Quo is : {num1 / num2}");
                    break;
                default:
                    Console.WriteLine("Invalid choice  ");
                    break;
            }
        }
    }
}
