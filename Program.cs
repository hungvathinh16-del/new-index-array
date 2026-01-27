using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] mang = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.Write("Enter X : ");
            int X;
            int.TryParse(Console.ReadLine(), out X);

            Console.Write("Enter index : ");
            int index;
            int.TryParse(Console.ReadLine(), out index);

            Console.WriteLine();

            if (index <= 1 || index >= mang.Length - 1)
            {
                Console.WriteLine("Error");
            }
            else
            {
                Array.Resize(ref mang, mang.Length + 1);

                for (int i = mang.Length - 1; i > index; i--)
                {
                    mang[i] = mang[i - 1];
                }

                mang[index] = X;

                foreach (int i in mang)
                {
                    Console.WriteLine(i);
                }
            }   
        }
    }
}
