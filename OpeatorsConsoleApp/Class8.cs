using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpeatorsConsoleApp
{
    internal class Class8
    {
        static void Main (string[] args)
        {
            int sub1 = 30;
            int sub2 = 60;
            int sub3 = 70;
            string res = sub1 > 34 && sub2 > 34 && sub3 > 34 ? "Passed" :"Failed";
            Console.WriteLine(res);
        }
    }
}
