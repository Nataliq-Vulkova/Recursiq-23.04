using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_4
{
    internal class Program
    {
        static int StepenRecursiq(int a, int n)
        {
            if(n == 0)
            {
                return 1;
            }
            else
            {
                return a * StepenRecursiq(a, n - 1);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Otricatelno chislo -> ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Stepen -> ");
            int n = int.Parse(Console.ReadLine());

            if (n > 0 || n % 2 == 0)
            {
                int result = StepenRecursiq(a, n);
                Console.WriteLine($"Result -> {result}");
            }
            else
            {
                Console.WriteLine("N trqbwa da e polojitelno chetno chislo");
            }
        }
    }
}
