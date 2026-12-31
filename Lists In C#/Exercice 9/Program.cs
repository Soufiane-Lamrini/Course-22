using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 10, 25, 30, 47 };

            Console.WriteLine($"Le premier nombre plus grand que 20: {numbers.Find(x => x > 20)}");

            Console.WriteLine($"les nombres plus grands que 20: {string.Join(", ", numbers.FindAll(x => x > 20))}");

            Console.WriteLine($"Un nombre plus grand que 100: {numbers.Find(x => x > 100)}");

        }
    }
}
