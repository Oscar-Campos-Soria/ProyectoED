using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
   
        public class Pila
        {
            private Nodo tope; // El elemento de mero arriba

            public Pila()
            {
                tope = null;
            }

            // En Pilas, "Agregar" se llama "Push"
            public void Push(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (tope == null)
                {
                    tope = nuevo;
                }
                else
                {
                    // El nuevo va encima del tope actual
                    nuevo.Siguiente = tope;
                    tope = nuevo;
                }
            }

            // Método opcional: Eliminar (Pop)
            public void Pop()
            {
                if (tope != null)
                {
                    tope = tope.Siguiente; // El tope pasa al de abajo
                }
            }

            public void Dibujar(Graphics g)
            {
                if (tope == null) return;

                Nodo actual = tope;

                // Coordenadas: Centrado en la pantalla
                int x = 200;
                int y = 50; // Empezamos desde arriba
                int ancho = 80;
                int alto = 40; // Rectángulos más aplastados para parecer platos

                Pen pincel = new Pen(Color.Black, 2);
                Brush relleno = Brushes.Orange; // Color Naranja para la Pila
                Font fuente = new Font("Arial", 14, FontStyle.Bold);
                Brush colorTexto = Brushes.White;

                while (actual != null)
                {
                    actual.Rectangulo = new Rectangle(x, y, ancho, alto);

                    // Dibujar el nodo (Rectángulo en vez de círculo para variar)
                    g.FillRectangle(relleno, actual.Rectangulo);
                    g.DrawRectangle(pincel, actual.Rectangulo);

                    // Texto centrado
                    g.DrawString(actual.Dato.ToString(), fuente, colorTexto, x + 25, y + 10);

                    // Dibujar una flecha pequeña hacia abajo (indicando el siguiente)
                    if (actual.Siguiente != null)
                    {
                        Pen plumaFlecha = new Pen(Color.Gray, 2);
                        plumaFlecha.CustomEndCap = new System.Drawing.Drawing2D.AdjustableArrowCap(3, 3);
                        g.DrawLine(plumaFlecha, x + (ancho / 2), y + alto, x + (ancho / 2), y + alto + 10);
                    }

                    actual = actual.Siguiente;
                    y += 50; // Bajamos para el siguiente "plato"
                }

                // Dibujar una base decorativa
                g.DrawLine(new Pen(Color.Black, 3), x - 10, y, x + ancho + 10, y);
            }
        }
    
}
