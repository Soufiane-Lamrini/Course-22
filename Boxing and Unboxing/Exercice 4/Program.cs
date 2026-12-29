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

            try
            {

                int n = 5;
                object o = n;
                int result = (int)o;
                Console.WriteLine(result);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error message: {e.ToString()}");
            }
        }
    }
}
