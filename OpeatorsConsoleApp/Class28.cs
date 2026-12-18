using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class28
    {
        static void Main (string[] args)
        {
            Console.Write("Enter num1 : ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter num2 : ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Add  Sub  Mul  Div  Enter Your Choice : ");
            string cho = Console.ReadLine();
            switch (cho)
            {
                case "Add":
                    Console.WriteLine($"Sum is : {num1+num2}");
                    break;
                case "Sub":
                    Console.WriteLine($"Sub is : {num1 - num2}");
                    break;
                case "Mul":
                    Console.WriteLine($"Mul is : {num1 * num2}");
                    break;
                case "Div":
                    Console.WriteLine($"Quo is : {num1 / num2}");
                    break;
                default:
                    Console.WriteLine("Invalid choice  ");
                    break;
            }
        }
    }
}
