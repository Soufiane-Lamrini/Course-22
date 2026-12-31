using System;
using System.Collections;


namespace Exercice_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable produits = new Hashtable();

            produits.Add("cle usb", 25);
            produits.Add("casque", 60);
            produits.Add("clavier", 90);

            foreach (DictionaryEntry e in produits)
            {
                Console.WriteLine($"{e.Key} : {e.Value} DH");
            }
            produits["casque"] = 50;

            produits.Remove("cle usb");

            if (produits.ContainsKey("casque"))
            {
                int x = (int)produits["casque"] + 10;
                Console.WriteLine($"Nouveau prix calculé : {x} DH");
            }

        }
    }
}
