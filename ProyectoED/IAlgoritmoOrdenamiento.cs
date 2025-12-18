using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public interface IAlgoritmoOrdenamiento
        {
            // Método que todas las clases deben tener obligatoriamente
            Task Ordenar(int[] arreglo, Action actualizarVista, int velocidad);
        }
}

