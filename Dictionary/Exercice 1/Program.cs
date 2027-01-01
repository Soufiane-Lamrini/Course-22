using System;
using System.Collections.Generic;


namespace Exercice_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> stock = new Dictionary<string, int>()
            {{"Casque", 10 }, {"Haut-Parleur", 20 }, {"Clavier", 15 } };

            foreach(KeyValuePair<string, int> kvp in stock)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }

            Console.WriteLine($"Nombre de produits : {stock.Count}");

            stock["Clavier"] = 24;

            stock["Ecouteur"] = 6;

            stock.Remove("Casque");

            Console.WriteLine("Apres les changement");
            foreach (KeyValuePair<string, int> kvp in stock)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }

            if (!stock.ContainsKey("Souris"))
            {
                stock["Souris"] = 22;
                Console.WriteLine("Souris ajouter avec succes");
            }
            else
            {
                Console.WriteLine("Impossible d'ajouter souris car est deja existe");
            }

            if (!stock.ContainsKey("Souris"))
            {
                stock["Souris"] = 22;
                Console.WriteLine("Souris ajouter avec succes");
            }
            else
            {
                Console.WriteLine("Impossible d'ajouter souris car est deja existe");
            }

            if (stock.TryGetValue("Clavier", out int q))
            {
                Console.WriteLine($"Voici la quantite de Clavier: {q}");
            }
            else
            {
                Console.WriteLine("Introuvable");
            }

            if (stock.TryGetValue("Casque", out int q1))
            {
                Console.WriteLine($"Voici la quantite de Casque: {q1}");
            }else
            {
                Console.WriteLine("Introuvable");
            }


        }
    }
}
