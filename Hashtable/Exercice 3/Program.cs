using System;
using System.Collections;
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
            Hashtable phones = new Hashtable();
            phones.Add("Ali", "0611223344");
            phones.Add("Sara", "0655667788");

            Console.WriteLine("Ali existe ? " + phones.ContainsKey("Ali"));         
            Console.WriteLine("Inconnu existe ? " + phones.ContainsKey("Inconnu"));

            Console.WriteLine(phones["inconnue"]);
            //Aucun valeur car ca est un cle absente donc il retourne null


            if (!phones.ContainsKey("nouveauNom"))
            {
                phones.Add("nouveauNom", "nouveauNumero");
                Console.WriteLine($"{"nouveauNom"} a été ajouté.");
            }
            else
            {
                Console.WriteLine($"Impossible d'ajouter {"nouveauNom"} : cette clé existe déjà !");
            }
        }
    }
}
