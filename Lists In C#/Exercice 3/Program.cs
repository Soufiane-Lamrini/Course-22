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

            List<string> listPrenoms = new List<string>() { "Ali", "Soufiane", "Charaf" };

            Console.WriteLine("Afficher les prenoms en utilisant for");
            for (int i = 0; i < listPrenoms.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {listPrenoms[i]}");
            }


            Console.WriteLine("\n\nAfficher les prenoms en utilisant foreach");
            foreach (string prenom in listPrenoms)
            {
                Console.WriteLine(prenom);
            }

            Console.WriteLine("\n\nAfficher les prenoms en utilisant lambda");
            listPrenoms.ForEach(prenom => Console.WriteLine(prenom));
        }
    }
}
