using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_6_C__SEM11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Arreglo para guardar los precios de 5 productos.
            double[] precios = new double[5];

            // Primer recorrido: registrar precios.
            for (int i = 0; i < precios.Length; i++)
            {
                Console.Write($"Precio {i + 1}: ");
                precios[i] = double.Parse(Console.ReadLine());
            }

            Console.Write("Precio a buscar: ");
            double buscar = double.Parse(Console.ReadLine());

            int posicion = -1;

            // Segundo recorrido: buscar el precio.
            for (int i = 0; i < precios.Length; i++)
            {
                if (precios[i] == buscar)
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion != -1)
            {
                Console.Write("Nuevo precio: ");
                double nuevo = double.Parse(Console.ReadLine());

                precios[posicion] = nuevo;

                Console.WriteLine($"El precio {buscar} cambia a {nuevo}");
            }
            else
            {
                Console.WriteLine("Precio no encontrado");
            }
        }
    }
}
