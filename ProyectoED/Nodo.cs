using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing; // <--- IMPORTANTE: Necesario para usar "Rectangle"

namespace ProyectoED
{

    public class Nodo
    {
        // 1. DATOS
        public int Dato;
        public Rectangle Rectangulo;

        // 2. PUNTEROS (Variables)
        public Nodo Siguiente;
        public Nodo Anterior;
        public Nodo Izquierda; // Para Árboles
        public Nodo Derecha;   // Para Árboles

        // 3. CONSTRUCTOR
        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
            Izquierda = null;
            Derecha = null;
        }
    }
}