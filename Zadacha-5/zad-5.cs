using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_5
{
    internal class Program
    {
        static int FindMin(int[] numbers, int index)
        {
            if(index == numbers.Length - 1)
            {
                return numbers[index];
            }
            else
            {
                int min = FindMin(numbers, index + 1);
                return Math.Min(numbers[index], min);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine());
            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Number {i+1} -> ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            int result = FindMin(numbers, 0);
            Console.WriteLine($"Min -> {result}");
        }
    }
}
