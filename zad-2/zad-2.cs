using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_2
{
    internal class Program
    {
        static long InterativenVariant(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            if (n == 2)
            {
                return 2;
            }
            long N1 = 1;
            long N2 = 2;
            long result = 0;
            for (int i = 3; i <= n; i++)
            {
                result = 3 * N2 - N1;
                N1 = N2;
                N2 = result;
            }
            return result;
        }
        static long RecursivenVariant(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            if (n == 2)
            {
                return 2;
            }
            else
            {
                return 3 * RecursivenVariant(n-1) - RecursivenVariant(n - 2);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("---Interativen variant---");
            Console.WriteLine(InterativenVariant(n));
            Console.WriteLine("---Recursiven variant---");
            Console.WriteLine(RecursivenVariant(n));
        }
    }
}
