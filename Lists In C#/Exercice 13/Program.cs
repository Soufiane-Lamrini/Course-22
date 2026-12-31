using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_13
{
    /*Pars du tableau { 5, 15, 25 }.
Vérifie avec Any s'il y a un nombre plus grand que 20.
Essaie tab.Exists(...). Que dit le compilateur ?
Convertis en List, ajoute 35, puis utilise Exists.*/
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 5, 15, 25 };

            Console.WriteLine($"il y a un nombre plus grand que 20: {(arr.Any(x => x > 20) ? "oui" : "non")}");

            //Console.WriteLine($"il y a un nombre plus grand que 20: {(arr.Exists(x => x > 20) ? "oui" : "non")}");
            //Parmi les arguments spécifiés, aucun ne correspond au paramètre obligatoire 'match' de 'Array.Exists<T>(T[], Predicate<T>)'

            List<int> list = new List<int>(arr);
            list.Add(35);
            Console.WriteLine(string.Join(", ", list));      // 5, 15, 25, 35
            Console.WriteLine(list.Exists(x => x > 20));     // True

        }
    }
}
