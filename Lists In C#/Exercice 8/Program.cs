using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 10, 25, 30, 47 };

            Console.WriteLine($"est-ce que 25 existe ? {(numbers.Contains(25) ? "oui" : "non")}");

            Console.WriteLine($"y a-t-il un nombre négatif ? {(numbers.Exists(n => n < 0) ? "oui" : "non")}");

            Console.WriteLine($"y a-t-il un nombre plus grand que 40 ? {(numbers.Any(n => n > 40) ? "oui" : "non")}");


            Console.ReadKey();
        }
    }
}
