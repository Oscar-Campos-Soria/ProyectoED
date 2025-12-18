using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class ListaSimple
        {
            private Nodo cabeza; // El inicio de la lista

            public ListaSimple()
            {
                cabeza = null;
            }

            // Método para agregar un número a la lista
            public void Agregar(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (cabeza == null)
                {
                    cabeza = nuevo;
                }
                else
                {
                    // Recorremos hasta el final para agregar el nuevo
                    Nodo actual = cabeza;
                    while (actual.Siguiente != null)
                    {
                        actual = actual.Siguiente;
                    }
                    actual.Siguiente = nuevo;
                }
            }

            // Método para dibujar la lista en el PictureBox
            public void Dibujar(Graphics g)
            {
                if (cabeza == null) return;

                Nodo actual = cabeza;
                int x = 50;  // Posición inicial X
                int y = 100; // Posición inicial Y (a media altura)
                int ancho = 50; // Tamaño de la bolita

                Pen pincel = new Pen(Color.White, 2);
                Brush relleno = Brushes.Cyan;
                Font fuente = new Font("Arial", 16, FontStyle.Bold);
                Brush colorTexto = Brushes.Black;

                while (actual != null)
                {
                    // 1. Guardamos la posición del nodo actual (para usarla después si necesitamos)
                    actual.Rectangulo = new Rectangle(x, y, ancho, ancho);

                    // 2. Dibujar la flecha hacia el siguiente (si existe)
                    if (actual.Siguiente != null)
                    {
                        // Dibujamos una línea desde este nodo hasta donde estará el siguiente
                        g.DrawLine(pincel, x + ancho, y + (ancho / 2), x + 80, y + (ancho / 2));

                        // Dibujar la punta de la flecha (un triangulito simple)
                        Point[] flecha = {
                        new Point(x + 80, y + (ancho / 2)),
                        new Point(x + 70, y + (ancho / 2) - 5),
                        new Point(x + 70, y + (ancho / 2) + 5)
                    };
                        g.FillPolygon(Brushes.White, flecha);
                    }

                    // 3. Dibujar el Nodo (Círculo)
                    g.FillEllipse(relleno, actual.Rectangulo);
                    g.DrawEllipse(pincel, actual.Rectangulo);

                    // 4. Dibujar el Número adentro
                    // Ajustamos un poco para centrar el texto
                    g.DrawString(actual.Dato.ToString(), fuente, colorTexto, x + 10, y + 10);

                    // 5. Moverse a la derecha para el siguiente nodo
                    actual = actual.Siguiente;
                    x += 80; // Dejamos espacio entre nodos
                }
            }
        }
    
}
