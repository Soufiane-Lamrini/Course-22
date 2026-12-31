using System;
using System.Collections;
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
            string st = "Casablanca";
            Hashtable compteur = new Hashtable();


            foreach (char c in st)
            {
                if (!compteur.ContainsKey(c))
                    compteur[c] = 1;
                else
                    compteur[c] = (int)compteur[c] + 1;
            }


            foreach (DictionaryEntry e in compteur)
            {
               Console.WriteLine($"{e.Key}: {e.Value}");
            }
        }
    }
}
