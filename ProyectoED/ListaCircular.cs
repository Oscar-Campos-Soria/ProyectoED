using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
  
       
        public class ListaCircular
        {
            private Nodo cabeza;

            public ListaCircular()
            {
                cabeza = null;
            }

            // Método Agregar (Cierra el círculo)
            public void Agregar(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (cabeza == null)
                {
                    cabeza = nuevo;
                    cabeza.Siguiente = cabeza; // Se apunta a sí mismo
                }
                else
                {
                    Nodo actual = cabeza;
                    // Buscamos el último nodo (el que apunta a la cabeza)
                    while (actual.Siguiente != cabeza)
                    {
                        actual = actual.Siguiente;
                    }

                    // Insertamos el nuevo al final
                    actual.Siguiente = nuevo;
                    nuevo.Siguiente = cabeza; // El nuevo cierra el círculo apuntando al inicio
                }
            }

            // Método Dibujar
            public void Dibujar(Graphics g)
            {
                if (cabeza == null) return;

                Nodo actual = cabeza;
                int x = 50;
                int y = 200; // Un poco más abajo para diferenciar
                int ancho = 50;

                // Configuración de dibujo
                Pen lapiz = new Pen(Color.Black, 2);
                Font fuente = new Font("Arial", 14, FontStyle.Bold);
                Brush relleno = Brushes.MediumOrchid; // Color Orquídea para diferenciar

                do
                {
                    // Dibujar nodo
                    Rectangle rect = new Rectangle(x, y, ancho, ancho);
                    g.FillEllipse(relleno, rect);
                    g.DrawEllipse(lapiz, rect);
                    g.DrawString(actual.Dato.ToString(), fuente, Brushes.White, x + 10, y + 15);

                    // Dibujar flecha
                    if (actual.Siguiente != cabeza)
                    {
                        // Flecha recta normal
                        Pen flecha = new Pen(Color.Black, 2);
                        flecha.CustomEndCap = new AdjustableArrowCap(4, 4);
                        g.DrawLine(flecha, x + ancho, y + 25, x + 80, y + 25);
                    }
                    else
                    {
                        // --- FLECHA DE RETORNO (Curva) ---
                        // Dibuja una línea curva por debajo que regresa al inicio
                        Pen flechaRetorno = new Pen(Color.DarkViolet, 2);
                        flechaRetorno.CustomEndCap = new AdjustableArrowCap(4, 4);
                        flechaRetorno.DashStyle = DashStyle.Dash; // Línea punteada

                        // Coordenadas para la curva
                        Point inicio = new Point(x + 25, y + 50); // Abajo del último
                        Point fin = new Point(50 + 25, y + 50);   // Abajo del primero
                        Point control1 = new Point(x, y + 100);   // Curvatura
                        Point control2 = new Point(50, y + 100);  // Curvatura

                        g.DrawBezier(flechaRetorno, inicio, control1, control2, fin);
                    }

                    actual = actual.Siguiente;
                    x += 80;

                } while (actual != cabeza); // Se detiene cuando damos la vuelta completa
            }
        }
    
}
