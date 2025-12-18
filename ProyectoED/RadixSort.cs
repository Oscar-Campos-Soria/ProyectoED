using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
  
        public class RadixSort : IAlgoritmoOrdenamiento
        {
            private Action _actualizarVista;
            private int _velocidad;

            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                _actualizarVista = actualizarVista;
                _velocidad = velocidad;

                // Encontrar el número máximo para saber cuántos dígitos tiene
                int max = obtenerMax(arreglo);

                // Hacer counting sort para cada posición (1s, 10s, 100s...)
                for (int exp = 1; max / exp > 0; exp *= 10)
                {
                    await CountSort(arreglo, exp);
                }
            }

            private int obtenerMax(int[] arr)
            {
                int max = arr[0];
                foreach (int item in arr)
                    if (item > max) max = item;
                return max;
            }

            private async Task CountSort(int[] arr, int exp)
            {
                int n = arr.Length;
                int[] output = new int[n];
                int[] count = new int[10];

                // Inicializar conteo
                for (int i = 0; i < 10; i++) count[i] = 0;

                // Contar ocurrencias
                for (int i = 0; i < n; i++)
                    count[(arr[i] / exp) % 10]++;

                // Cambiar count[i] para que contenga la posición actual de este dígito en output[]
                for (int i = 1; i < 10; i++)
                    count[i] += count[i - 1];

                // Construir el array de salida
                for (int i = n - 1; i >= 0; i--)
                {
                    output[count[(arr[i] / exp) % 10] - 1] = arr[i];
                    count[(arr[i] / exp) % 10]--;
                }

                // Copiar el array de salida al original (Aquí animamos)
                for (int i = 0; i < n; i++)
                {
                    arr[i] = output[i];
                    _actualizarVista();
                    // Ponemos un delay un poco mayor para ver el efecto de "barrido"
                    await Task.Delay(_velocidad + 20);
                }
            }
        }
    
}
