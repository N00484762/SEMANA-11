using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_5_C__SEM11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Arreglo para guardar las temperaturas de 7 días.
            int[] temperaturas = new int[7];

            // Primer recorrido: registrar las temperaturas.
            for (int i = 0; i < temperaturas.Length; i++)
            {
                Console.Write($"Temperatura del día {i + 1}: ");
                temperaturas[i] = int.Parse(Console.ReadLine());
            }

            int posicion = -1;

            // Segundo recorrido: buscar la primera temperatura mayor a 30.
            for (int i = 0; i < temperaturas.Length; i++)
            {
                if (temperaturas[i] > 30)
                {
                    posicion = i;
                    break;
                }
            }

            // Mostrar resultado.
            if (posicion != -1)
            {
                Console.WriteLine($"Primera alerta en día {posicion + 1}");
            }
            else
            {
                Console.WriteLine("No hubo alerta");
            }
        }
    }
}
