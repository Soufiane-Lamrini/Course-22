using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 1, 2, 3 };

            int[] arr = list.ToArray();

            arr[0] = 100;

            Console.WriteLine("Les element de array");
            foreach (int i in arr)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("Les element de la liste");
            list.ForEach(i => Console.WriteLine(i));
        }
    }
}
