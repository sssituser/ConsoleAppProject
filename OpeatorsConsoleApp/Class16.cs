using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    // $1 - 90
    internal class Class16
    {
        static void Main (string[] args)
        {
            Console.Write("Enter No of $ : ");
            int dollars = int.Parse(Console.ReadLine());

            Console.WriteLine($"${dollars} In Rupees : {dollars*90}");



        }
    }
}
