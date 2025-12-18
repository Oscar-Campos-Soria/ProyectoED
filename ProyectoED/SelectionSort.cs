using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
   
        public class SelectionSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                int n = arreglo.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    int min_idx = i;
                    for (int j = i + 1; j < n; j++)
                    {
                        if (arreglo[j] < arreglo[min_idx])
                        {
                            min_idx = j;
                        }
                    }

                    // Intercambio
                    int temp = arreglo[min_idx];
                    arreglo[min_idx] = arreglo[i];
                    arreglo[i] = temp;

                    actualizarVista();
                    await Task.Delay(velocidad);
                }
            }
        }
}

