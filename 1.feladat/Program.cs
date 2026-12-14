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
            //biztonságos bekérés számadat esetén
            bool valtas = true;
            int n;
            Console.Write("Add meg az nxn mátrix méretét: ");
            valtas = int.TryParse(Console.ReadLine(), out n);
            while (valtas==false)
            {
                Console.WriteLine("Hibás számadat!");
                Console.Write("Add meg az nxn mátrix méretét: ");
                valtas = int.TryParse(Console.ReadLine(), out n);
            }
        
            //Console.WriteLine(valtas);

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

            //átlóösszeg
            int atloOsszeg = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                atloOsszeg += matrix[i, i];
            }
            Console.WriteLine($"Az átlóban lévő elemek átlaga: {atloOsszeg / matrix.GetLength(0)}");

            //int atloOsszeg = 0;
            //for (int i = 0; i < matrix.GetLength(0); i++)
            //{
            //    for (int j = 0; j < matrix.GetLength(1); j++)
            //    {
            //        if (i==j)
            //        {
            //            atloOsszeg += matrix[i, j]; 
            //        }
            //    }
            //}
            //Console.WriteLine($"Az átlóban lévő elemek összege: {atloOsszeg}");


            Console.ReadKey();  
        }
    }
}
