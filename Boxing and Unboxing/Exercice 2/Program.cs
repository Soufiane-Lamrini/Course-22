using System;


namespace Exercice_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double price = 9.5;

            object obj = price;

            double newPrice = (double)obj;

            newPrice += 1;

            Console.WriteLine(newPrice);

        }
    }
}
