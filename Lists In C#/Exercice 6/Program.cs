using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 44, 22, 9, -6, 11, 3 };

            numbers.Sort();
            Console.WriteLine($"List des nombres en ordre croissant: {string.Join(", ", numbers)}");

            numbers.Reverse();
            Console.WriteLine($"List des nombres en ordre decroissant: {string.Join(", ", numbers)}");

        }
    }
}
