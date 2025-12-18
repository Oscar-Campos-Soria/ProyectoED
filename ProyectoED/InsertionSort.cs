using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class InsertionSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                int n = arreglo.Length;
                for (int i = 1; i < n; ++i)
                {
                    int key = arreglo[i];
                    int j = i - 1;

                    // Mover los elementos del arreglo que son mayores que la key
                    // a una posición adelante de su posición actual
                    while (j >= 0 && arreglo[j] > key)
                    {
                        arreglo[j + 1] = arreglo[j];
                        j = j - 1;

                        actualizarVista();
                        // Aumentamos un poco el delay aquí porque hace muchos movimientos rápidos
                        await Task.Delay(velocidad);
                    }
                    arreglo[j + 1] = key;

                    actualizarVista();
                    await Task.Delay(velocidad);
                }
            }
        }
}
