using System;
using System.Collections;
using System.Collections.Generic;

namespace Exercice_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList array = new ArrayList();

            array.Add(10);
            array.Add(20);
            array.Add(30);

            int Sum = 0;
            foreach (int i in array)
            {
                Sum += i; 
            }

            Console.WriteLine("La somme est : " + Sum);

            List<int> list = new List<int>();

            list.Add(10);
            list.Add(20);
            list.Add(30);

            int Tot = 0;
            foreach (int i in list)
            {
                Tot += i;
            }

            Console.WriteLine("La somme est : " + Tot);
        }
    }
}
