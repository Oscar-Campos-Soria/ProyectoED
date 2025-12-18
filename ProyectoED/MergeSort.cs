using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class MergeSort : IAlgoritmoOrdenamiento
        {
            private Action _actualizarVista;
            private int _velocidad;

            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                _actualizarVista = actualizarVista;
                _velocidad = velocidad;
                await OrdenarMerge(arreglo, 0, arreglo.Length - 1);
            }

            private async Task OrdenarMerge(int[] arr, int izquierda, int derecha)
            {
                if (izquierda < derecha)
                {
                    int medio = izquierda + (derecha - izquierda) / 2;

                    await OrdenarMerge(arr, izquierda, medio);
                    await OrdenarMerge(arr, medio + 1, derecha);

                    await Merge(arr, izquierda, medio, derecha);
                }
            }

            private async Task Merge(int[] arr, int izquierda, int medio, int derecha)
            {
                int n1 = medio - izquierda + 1;
                int n2 = derecha - medio;

                int[] L = new int[n1];
                int[] R = new int[n2];

                for (int i = 0; i < n1; ++i) L[i] = arr[izquierda + i];
                for (int j = 0; j < n2; ++j) R[j] = arr[medio + 1 + j];

                int k = izquierda;
                int x = 0, y = 0;

                while (x < n1 && y < n2)
                {
                    if (L[x] <= R[y])
                    {
                        arr[k] = L[x];
                        x++;
                    }
                    else
                    {
                        arr[k] = R[y];
                        y++;
                    }
                    // Animamos cada vez que colocamos un valor en su sitio final
                    _actualizarVista();
                    await Task.Delay(_velocidad);
                    k++;
                }

                while (x < n1)
                {
                    arr[k] = L[x];
                    x++;
                    k++;
                    _actualizarVista();
                    await Task.Delay(_velocidad);
                }

                while (y < n2)
                {
                    arr[k] = R[y];
                    y++;
                    k++;
                    _actualizarVista();
                    await Task.Delay(_velocidad);
                }
            }
        }
}

