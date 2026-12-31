using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { -8, 3, -1, 10, -4 };

            Console.WriteLine($"List des nombres en ordre decroissant: {string.Join(", ", numbers.OrderByDescending(n => n))}");

            Console.WriteLine($"List des nombres original: {string.Join(", ", numbers)}");

            numbers.Sort((a, b) => Math.Abs(a).CompareTo(Math.Abs(b)));
            Console.WriteLine($"List des nombres tries avec la valeur absolu: {string.Join(", ", numbers)}");
        }
    }
}
