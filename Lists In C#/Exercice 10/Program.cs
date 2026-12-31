using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>() { "Casablanca", "Rabat", "Fes", "Agadir", "Tanger", "Nador" };

            Console.WriteLine($"La première ville de plus de 5 lettres: {list.Find(x => x.Length > 5)}");

            Console.WriteLine($"Toutes les villes qui finissent par \"r\": {string.Join(", ", list.FindAll(x => x.EndsWith("r")))}");

            Console.WriteLine($"est - ce qu'une ville commence par \"M\": {(list.Exists(x => x.StartsWith("M"))? "Oui": "Non")}");

        }
    }
}
