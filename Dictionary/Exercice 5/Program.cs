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
            var contacts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Soufiane", "0651395588"},
                { "Charaf", "0651395588"},
                { "Adam", "0651395588"}
            };

            Console.WriteLine("Entrez un nom:");
            string nom = Console.ReadLine().Trim();

            if (contacts.TryGetValue(nom, out string numero))
            {
                Console.WriteLine($"Voici le numero: {numero}");
            }
            else
            {
                Console.WriteLine("Contact introuvable");
            }
        }
    }
}
