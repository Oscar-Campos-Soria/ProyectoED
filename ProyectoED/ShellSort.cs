using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
  
        public class ShellSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                int n = arreglo.Length;

                // Empezamos con un salto grande, luego lo vamos reduciendo
                for (int gap = n / 2; gap > 0; gap /= 2)
                {
                    for (int i = gap; i < n; i += 1)
                    {
                        int temp = arreglo[i];
                        int j;
                        for (j = i; j >= gap && arreglo[j - gap] > temp; j -= gap)
                        {
                            arreglo[j] = arreglo[j - gap];
                            actualizarVista();
                            await Task.Delay(velocidad); // Pausa para ver el movimiento
                        }
                        arreglo[j] = temp;
                        actualizarVista();
                        await Task.Delay(velocidad);
                    }
                }
            }
        }
}
