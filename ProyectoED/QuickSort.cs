using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class QuickSort : IAlgoritmoOrdenamiento
        {
            private Action _actualizarVista;
            private int _velocidad;

            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                _actualizarVista = actualizarVista;
                _velocidad = velocidad;
                await QuickSortRecursivo(arreglo, 0, arreglo.Length - 1);
            }

            private async Task QuickSortRecursivo(int[] arr, int low, int high)
            {
                if (low < high)
                {
                    int pi = await Partition(arr, low, high);
                    await QuickSortRecursivo(arr, low, pi - 1);
                    await QuickSortRecursivo(arr, pi + 1, high);
                }
            }

            private async Task<int> Partition(int[] arr, int low, int high)
            {
                int pivot = arr[high];
                int i = (low - 1);

                for (int j = low; j < high; j++)
                {
                    if (arr[j] < pivot)
                    {
                        i++;
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;

                        _actualizarVista();
                        await Task.Delay(_velocidad);
                    }
                }

                int temp2 = arr[i + 1];
                arr[i + 1] = arr[high];
                arr[high] = temp2;

                _actualizarVista();
                await Task.Delay(_velocidad);

                return i + 1;
            }
        }
    
}
