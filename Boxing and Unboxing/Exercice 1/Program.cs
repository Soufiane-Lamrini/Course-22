
using System;

namespace Exercice_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int age = 19;
            object obj = age;

            Console.WriteLine($"Age using value type: {age}");
            Console.WriteLine($"Age using object    : {obj}");
    
            Console.ReadLine();
        }
    }
}
