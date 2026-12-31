using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_11
{
    public class clsProduct
    {
        public string Name { get; set; }
        public float Price { get; set; }

        public clsProduct(string name, float price)
        {
            Name = name;
            Price = price;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<clsProduct> list = new List<clsProduct>() {
                new clsProduct("Clavier", 40),
                new clsProduct("Souris", 50),
                new clsProduct("Casque", 35),
                new clsProduct("Haut-Parleur", 50),
            };

            Console.WriteLine("Voici les products de notre magasin:");
            foreach (clsProduct item in list)
            {
                Console.WriteLine($"{item.Name} : {item.Price} DH");
            }

            clsProduct p = list.Find(x => x.Name == "Souris");
            if (p != null)
            {
                p.Price = 48;
            }     
            
            list.RemoveAll(pr => pr.Price < 50);

            Console.WriteLine("Voici les products de notre magasin apres la supression des produit inferieur a 50:");
            foreach (clsProduct item in list)
            {
                Console.WriteLine($"{item.Name} : {item.Price} DH");
            }
        }
    }
}
