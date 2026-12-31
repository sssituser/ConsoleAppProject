using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppArray
{
    internal class Program
    {
        // It is variable which can be used strore collection homogeneous elements in a sequential order.
        // Its index starts from 0 onwards
       
        // Array is the collection of homogeneous elements.

        // Arrays are of three types
        /*
         * Single Dimesional array.
         * Rectangular Array or Multi-dimensional array.
         * Jagged Array.
         * 
         * 
         * Single Dimensional Arraay : An array with only dimension is called single dimensional array.
         * 
         * DataType[ ]  varname = new DataType[size]; //  Instantiation of the Array
         * 
         * int[] a = new int[5];
         * a can hold five elements  a[0]  a[1]  a[2]  a[3]  a[4]
         * 
         * float[] f = new float[4]; f[0] f[1] f[2] f[3]
         * 
         * string[] strs = new string[3];
         * strs[0]  strs[1]  strs[2]
         * 
         */

        
        static void Main (string[] args)
        {
            int[] a = new int[3];
            a[0] = 10;
            a[1] = 56;
            a[2] = 45;
            Console.WriteLine(a[0]);
            Console.WriteLine(a[1]);
            Console.WriteLine(a[2]);
          




        }
    }
}
