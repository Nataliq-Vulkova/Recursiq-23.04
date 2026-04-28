using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursiq_23._04
{
    internal class Program
    {
        static void RecursiqList(int n, List<int> numbers)
        {
            if(n <= 1)
            {
                numbers.Add(int.Parse(Console.ReadLine()));
            }
            else
            {
                RecursiqList(n - 1, numbers);
                numbers.Add(int.Parse(Console.ReadLine()));
            }
        }
        static void Main(string[] args)
        {
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine());
            List<int> numbers = new List<int>();
            RecursiqList(n, numbers);
            Console.WriteLine(string.Join(" >> ", numbers));
        }
    }
}
