using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_3
{
    internal class Program
    {
        static long Factoriel(long p)
        {
            if(p <= 1)
            {
                return 1;
            }
            else
            {
                return p * Factoriel(p - 1);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("P = ");
            long p = long.Parse(Console.ReadLine());
            Console.WriteLine("---Result---");
            Console.WriteLine(Factoriel(p));

        }
    }
}
