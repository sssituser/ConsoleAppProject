using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    /*
     * Create a console Application 
     * which reads two numbers and
     *  shows the Menu
     * 1.Add 2.Sub 3.Mul 4.Dive Enter Your choice:,
     * after choosing the choice compiler executes selected choice only
     */
    internal class SwitchExample
    {
        static void Main (string[] args)
        {
            Console.Write("Enter num1 : ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter num2 : ");
            int num2 = int.Parse (Console.ReadLine());
            Menu:
            Console.Write("1.Add  2.Sub  3. Mul  4.Div  Enter Your Choice : ");
            int cho = int.Parse(Console.ReadLine());

            switch (cho)
            {
                case 1:
                    Console.WriteLine($"Sum is : {num1+num2}");  goto Menu;
                case 2:
                    Console.WriteLine($"Sub is : {num1 - num2}"); goto Menu;
                case 3:
                    Console.WriteLine($"Mul is : {num1 * num2}"); goto Menu;
                case 4:
                    Console.WriteLine($"Quo is : {num1/num2}");  goto Menu;
                default:
                    Console.WriteLine("Invalid choice  ");  goto Menu;
            }
        }
    }
}
