using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
   
        public class GnomeSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                int index = 0;
                int n = arreglo.Length;

                while (index < n)
                {
                    if (index == 0)
                        index++;
                    if (arreglo[index] >= arreglo[index - 1])
                        index++;
                    else
                    {
                        int temp = arreglo[index];
                        arreglo[index] = arreglo[index - 1];
                        arreglo[index - 1] = temp;

                        actualizarVista();
                        await Task.Delay(velocidad);

                        index--;
                    }
                }
            }
        }
    
}
