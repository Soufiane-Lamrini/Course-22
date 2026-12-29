using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int> { 10, 20, 30 };

            list.Add(40);

            Console.WriteLine($"List apres l'insertion de 40 a la fin: {string.Join(", ", list)}");

            list.Insert(0, 5);

            Console.WriteLine($"List apres l'insertion de 5 au debut: {string.Join(", ", list)}");

            list.InsertRange(3, new List<int> { 22, 25 });

            Console.WriteLine($"List apres l'insertion de 22 et 25 au debut: {string.Join(", ", list)}");

        }
    }
}
