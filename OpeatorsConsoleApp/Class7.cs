using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class7
    {
        static void Main (string[] args)
        {
            bool bl = true;
            string res = bl ? "Hi" : "bye";
            Console.WriteLine(res); // Hi

            int res1 = bl ? 10 : 20;
            Console.WriteLine(res1); // 10


            double res2 = bl ? 6.7 : 5.8; // res2 = 6.7
            Console.WriteLine(res2);



        }
    }
}
