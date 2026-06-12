using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_2_C__SEM11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese cantidad de estudiantes: ");
            int n = int.Parse(Console.ReadLine());

            double[] notas = new double[n];

            double suma = 0;

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nota " + (i + 1) + ": ");
                notas[i] = double.Parse(Console.ReadLine());

                suma += notas[i];
            }

            double minima = notas[0];
            double maxima = notas[0];

            for (int i = 1; i < n; i++)
            {
                if (notas[i] < minima)
                    minima = notas[i];

                if (notas[i] > maxima)
                    maxima = notas[i];
            }

            double promedio = suma / n;

            Console.WriteLine("Promedio: " + promedio.ToString("F2"));
            Console.WriteLine("Nota mínima: " + minima.ToString("F2"));
            Console.WriteLine("Nota máxima: " + maxima.ToString("F2"));
        }
    }
}
