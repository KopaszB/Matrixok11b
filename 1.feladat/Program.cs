using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg az nxn mátrix méretét: ");
            //int n = int.Parse(Console.ReadLine());

            //biztonságos bekérés számadat esetén
            int.TryParse(Console.ReadLine(), out int n);

            int[,] matrix = new int[n,n];
            Random r = new Random();
            int sorOsszeg = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = r.Next(-10, 21);
                    Console.Write($"{matrix[i,j],4}");
                    sorOsszeg += matrix[i,j];
                }
                Console.WriteLine($" | sorösszeg: {sorOsszeg}");
                sorOsszeg = 0;
                Console.WriteLine();
            }


            Console.ReadKey();  
        }
    }
}
