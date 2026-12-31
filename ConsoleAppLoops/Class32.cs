using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLoops
{

    /*
     * num = 5
        1
        1	2
        1	2	3
        1	2	3	4
        1	2	3	4	5
     */
    internal class Class32
    {
        static void Main (string[] args)
        {
            int num = 5;
            for(int i = 1; i <= num; i++)
            {
                for(int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("=================================================");
          
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{i}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("=================================================");
            int k = 1;
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{k++}\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("=================================================");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}\t");
                }
                Console.WriteLine();
            }

            for(int i = num-1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{j}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("=================================================");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{i}\t");
                }
                Console.WriteLine();
            }

            for (int i = num - 1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{i}\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("=================================================");
            k = 1;
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{k++}\t");
                }
                Console.WriteLine();
            }

            for (int i = num - 1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{k++}\t");
                }
                Console.WriteLine();
            }

            //   A B  C D E    Z, a b c d 
            Console.WriteLine("=================================================");
            k = 65;
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{(char)k++}\t");
                }
                Console.WriteLine();
            }

            for (int i = num - 1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{(char)k++}\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("=================================================");
            k = 97;
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{(char)k++}\t");
                }
                Console.WriteLine();
            }

            for (int i = num - 1; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{(char)k++}\t");
                }
                Console.WriteLine();
            }

        }
    }
}
