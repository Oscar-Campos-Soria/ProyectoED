using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
  
    
        public class BubbleSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                int n = arreglo.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (arreglo[j] > arreglo[j + 1])
                        {
                            // Intercambio
                            int temp = arreglo[j];
                            arreglo[j] = arreglo[j + 1];
                            arreglo[j + 1] = temp;

                            // Llamamos a la acción de dibujar que nos pasó el Form
                            actualizarVista();
                            await Task.Delay(velocidad);
                        }
                    }
                }
            }
        }
}

