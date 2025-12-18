using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
   
        public class HeapSort : IAlgoritmoOrdenamiento
        {
            private Action _actualizarVista; // Guardamos la acción para usarla en métodos privados
            private int _velocidad;

            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                _actualizarVista = actualizarVista;
                _velocidad = velocidad;
                int n = arreglo.Length;

                for (int i = n / 2 - 1; i >= 0; i--)
                    await Heapify(arreglo, n, i);

                for (int i = n - 1; i > 0; i--)
                {
                    int temp = arreglo[0];
                    arreglo[0] = arreglo[i];
                    arreglo[i] = temp;

                    _actualizarVista();
                    await Task.Delay(_velocidad);

                    await Heapify(arreglo, i, 0);
                }
            }

            private async Task Heapify(int[] arr, int n, int i)
            {
                int largest = i;
                int left = 2 * i + 1;
                int right = 2 * i + 2;

                if (left < n && arr[left] > arr[largest])
                    largest = left;

                if (right < n && arr[right] > arr[largest])
                    largest = right;

                if (largest != i)
                {
                    int swap = arr[i];
                    arr[i] = arr[largest];
                    arr[largest] = swap;

                    _actualizarVista();
                    await Task.Delay(_velocidad);

                    await Heapify(arr, n, largest);
                }
            }
        }
}
