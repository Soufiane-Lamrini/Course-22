using System;

namespace Exercice_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            object o = x;
            x = 50;
            Console.WriteLine(x);
            Console.WriteLine(o);

        }
    }
}
