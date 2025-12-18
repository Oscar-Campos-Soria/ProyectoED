using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
        public class CocktailSort : IAlgoritmoOrdenamiento
        {
            public async Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad)
            {
                bool intercambiado = true;
                int inicio = 0;
                int fin = arreglo.Length;

                while (intercambiado)
                {
                    intercambiado = false;

                    // De izquierda a derecha (como burbuja normal)
                    for (int i = inicio; i < fin - 1; ++i)
                    {
                        if (arreglo[i] > arreglo[i + 1])
                        {
                            int temp = arreglo[i];
                            arreglo[i] = arreglo[i + 1];
                            arreglo[i + 1] = temp;
                            intercambiado = true;
                            actualizarVista();
                            await Task.Delay(velocidad);
                        }
                    }

                    if (!intercambiado) break;

                    intercambiado = false;
                    fin = fin - 1;

                    // De derecha a izquierda (la vuelta)
                    for (int i = fin - 1; i >= inicio; i--)
                    {
                        if (arreglo[i] > arreglo[i + 1])
                        {
                            int temp = arreglo[i];
                            arreglo[i] = arreglo[i + 1];
                            arreglo[i + 1] = temp;
                            intercambiado = true;
                            actualizarVista();
                            await Task.Delay(velocidad);
                        }
                    }
                    inicio = inicio + 1;
                }
            }
        }
    
}
