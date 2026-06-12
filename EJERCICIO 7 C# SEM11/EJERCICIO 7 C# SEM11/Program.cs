using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_7_C__SEM11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] asistencia = new int[5];
            bool existeCero = false;
            int indiceModificar, nuevoValor;

            // Registrar asistencia
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Asistencia[{i}]: ");
                asistencia[i] = int.Parse(Console.ReadLine());
            }

            // Buscar si existe una sesión con 0 asistentes
            for (int i = 0; i < 5; i++)
            {
                if (asistencia[i] == 0)
                {
                    existeCero = true;
                }
            }

            if (existeCero)
            {
                Console.WriteLine("Alerta: existe una sesión con 0 asistentes");
            }
            else
            {
                Console.WriteLine("No hay sesión con 0 asistentes");
            }

            Console.Write("Índice a modificar: ");
            indiceModificar = int.Parse(Console.ReadLine());

            if (indiceModificar >= 0 && indiceModificar < 5)
            {
                Console.Write("Nuevo valor: ");
                nuevoValor = int.Parse(Console.ReadLine());

                asistencia[indiceModificar] = nuevoValor;

                Console.WriteLine($"Índice {indiceModificar} = {asistencia[indiceModificar]}");
            }
            else
            {
                Console.WriteLine("Índice no válido");
            }
        }
    }
}
