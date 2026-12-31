using System.Collections;


namespace Exercice_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable t = new Hashtable();
            t.Add("a", 1);
            t.Add("b", 2);
            int s = (int)t["a"];
        }
    }
}
