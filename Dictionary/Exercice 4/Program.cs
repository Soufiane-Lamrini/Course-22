using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> employees = new Dictionary<string, string>()
            { 
                { "Soufiane", "IT"},
                { "Charaf", "IT"},
                { "Anass", "RH"},
                { "Ilyass" , "Marketing"},
                { "Adam" , "Marketing"}
            };

            foreach (var departement in employees.GroupBy(x => x.Value))
            {
                Console.WriteLine(departement.Key);
                foreach(var emp in departement)
                {
                    Console.WriteLine($"- {emp.Key}");
                }
            }


        }
    }
}
