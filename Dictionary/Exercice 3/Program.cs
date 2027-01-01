using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> notes = new Dictionary<string, int>()
                { {"Ali", 15 } , {"Sara", 8}, {"Omar", 12 }, {"Lina", 18 }, {"Yassine", 9 } };



            var noteFiltring = notes.Where(x => x.Value >= 10);
            Console.WriteLine("Les notes supérieures ou égales à 10:");
            foreach (var note in noteFiltring)
            {
                Console.WriteLine($"{note.Key}: {note.Value}");
            }

            var nameFiltring = notes.Where(x => x.Key.StartsWith("Y"));
            Console.WriteLine("Les noms qui commencent par \"Y\":");
            foreach (var name in nameFiltring)
            {
                Console.WriteLine($"{name.Key}");
            }

            var SortedByNote = notes.OrderByDescending(x => x.Value);
            Console.WriteLine("Le classemnt par note:");
            foreach (var item in SortedByNote)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }

            var SortedByName = notes.OrderBy(x => x.Key);
            Console.WriteLine("Le tri par nom:");
            foreach (var name in SortedByName)
            {
                Console.WriteLine($"{name.Key}");
            }

            
            Console.WriteLine($"La somme des notes: {notes.Sum(x => x.Value)}");
            Console.WriteLine($"Le moyenne des notes: {notes.Average(x => x.Value)}");
            Console.WriteLine($"La meilleure note: {notes.Max(x => x.Value)}");
            Console.WriteLine($"La plus faible note: {notes.Min(x => x.Value)}");

            var allNames = notes.Select(x => x.Key);
            Console.WriteLine($"Les noms: {string.Join(", ", allNames)}");

        }
    }
}
