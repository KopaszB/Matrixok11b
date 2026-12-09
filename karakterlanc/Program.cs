using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karakterlanc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string szoveg = "AAABBCCCCDAA";
            List<int> lista = new List<int>();
            int szamlalo = 1;
            for (int i = 1; i < szoveg.Length; i++)
            {
                if (szoveg[i]==szoveg[i-1])
                {
                    szamlalo++;
                }
                else
                {
                    lista.Add(szamlalo);
                    szamlalo=1;
                }
            }
            lista.Add((int)szamlalo);
            Console.WriteLine(String.Join(" ",lista));


            Console.ReadKey();
        }
    }
}
