using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 3, 8, 12, 5, 20, 7, 14, 1 };

            Console.WriteLine($"Liste des nombres pairs: {string.Join(", ", list.Where(n => n % 2 == 0))}");

            Console.WriteLine($"Liste des nombres entre 5 et 15: {string.Join(", ", list.Where(n => n > 5 && n < 15))}");

            Console.WriteLine($"Liste des nombres aux index pairs: {string.Join(", ", list.Where((n, index) => index % 2 == 0))}");

            Console.ReadKey();
        }
    }
}
