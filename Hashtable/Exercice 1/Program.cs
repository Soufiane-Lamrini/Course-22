using System;
using System.Collections;


namespace Exercice_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable phones = new Hashtable();

            phones.Add("Numero 1", "06288484");
            phones.Add("Numero 2", "08484833");
            phones.Add("Numero 3", "34029394");

            phones["Numero 4"] = "03948484";

            foreach (DictionaryEntry e in phones)
            {
                Console.WriteLine($"{e.Key} : {e.Value}");
            }

            Console.WriteLine($"Nombre des numero de telephone est: {phones.Count}");


        }
    }
}
