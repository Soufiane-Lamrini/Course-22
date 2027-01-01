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
            string phrase = "le chat et le chien et le rat";
            string[] mots = phrase.Split(' ');

            Dictionary<string, int> compteur = new Dictionary<string, int>();

            foreach (string mot in mots)
            {
                if (!compteur.ContainsKey(mot))
                {
                    compteur[mot] = 1;
                }else
                {
                    compteur[mot] = (int)compteur[mot] + 1;
                }
            }

            foreach (KeyValuePair<string, int> item in compteur)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
        }
    }
}
