using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Class6
    {
        static void Main (string[] args)
        {
            Console.WriteLine($"Int Max Value is :{int.MaxValue} Min Value : {int.MinValue} Memroy : {sizeof(int)} bytes");
            Console.WriteLine($"Short Max Value is :{short.MaxValue} Min Value : {short.MinValue} Memroy : {sizeof(short)} bytes");
            Console.WriteLine($"Long Max Value is :{long.MaxValue} Min Value : {long.MinValue} Memroy : {sizeof(long)} bytes");
        }
    }
}
