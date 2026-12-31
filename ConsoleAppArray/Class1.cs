using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppArray
{
    internal class Class1
    {
        static void Main (string[] args)
        {
            Console.WriteLine("a array elements");
            int[] a = new int[3] {10,45,67 };
            Console.WriteLine($"{a[0]}   {a[1]}    {a[2]}");



            int[] x = { 45,34,23,56 };
            Console.WriteLine("x array elements");
            Console.WriteLine($"{x[0]}    {x[1]}     {x[2]}    {x[3]}");
        }
    }
}
