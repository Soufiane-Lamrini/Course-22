using System;
using System.Collections.Generic;

namespace Exercice_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> notes = new List<int> { 12, 8, 15 };

            notes.Add(10);

            notes[0] = 13;

            Console.WriteLine($"Liste des notes:  {string.Join(", ", notes)}");
            Console.WriteLine($"Nombre des notes dans la liste est: {notes.Count}");
        }
    }
}
