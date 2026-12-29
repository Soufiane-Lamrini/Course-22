using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> list = new List<int>() { 14, 9, 17, 11, 6 };

            Console.WriteLine($"Somme: {list.Sum()}");
            if (list.Count > 0)
                Console.WriteLine($"Moyenne: {list.Average()}");
            else
                Console.WriteLine("La liste est vide");

            Console.WriteLine($"Maximum: {list.Max()}");
            Console.WriteLine($"Minimum: {list.Min()}");
            Console.WriteLine($"Nombre: {list.Count()}");

            list.RemoveAll( x => x < 10 );

            Console.WriteLine("List apres suppression de tous les notes inferieures a 10");

            if (list.Count > 0)
                Console.WriteLine($"Nouvelle moyenne: {list.Average()}");
            else
                Console.WriteLine("La liste est vide");

        }
    }
}
