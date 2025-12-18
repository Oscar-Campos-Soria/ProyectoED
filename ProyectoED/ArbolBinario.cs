using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class ArbolBinario
        {
            public Nodo Raiz;

            public ArbolBinario()
            {
                Raiz = null;
            }

            // --- INSERTAR ---
            public void Insertar(int dato)
            {
                Nodo nuevo = new Nodo(dato);
                if (Raiz == null)
                    Raiz = nuevo;
                else
                    InsertarRecursivo(Raiz, nuevo);
            }

            private void InsertarRecursivo(Nodo actual, Nodo nuevo)
            {
                if (nuevo.Dato < actual.Dato)
                {
                    if (actual.Izquierda == null) actual.Izquierda = nuevo;
                    else InsertarRecursivo(actual.Izquierda, nuevo);
                }
                else if (nuevo.Dato > actual.Dato)
                {
                    if (actual.Derecha == null) actual.Derecha = nuevo;
                    else InsertarRecursivo(actual.Derecha, nuevo);
                }
            }

            // --- DIBUJAR ---
            public void Dibujar(Graphics g, int anchoPantalla)
            {
                if (Raiz == null) return;
                DibujarNodo(g, Raiz, anchoPantalla / 2, 50, anchoPantalla / 4);
            }

            private void DibujarNodo(Graphics g, Nodo actual, int x, int y, int separacion)
            {
                if (actual == null) return;
                int radio = 30;

                // Líneas
                if (actual.Izquierda != null)
                {
                    g.DrawLine(Pens.Black, x, y + 15, x - separacion, y + 60 + 15);
                    DibujarNodo(g, actual.Izquierda, x - separacion, y + 60, separacion / 2);
                }
                if (actual.Derecha != null)
                {
                    g.DrawLine(Pens.Black, x, y + 15, x + separacion, y + 60 + 15);
                    DibujarNodo(g, actual.Derecha, x + separacion, y + 60, separacion / 2);
                }

                // Nodo
                Rectangle rect = new Rectangle(x - 15, y, radio, radio);
                g.FillEllipse(Brushes.LightBlue, rect);
                g.DrawEllipse(Pens.Black, rect);
                g.DrawString(actual.Dato.ToString(), new Font("Arial", 10, FontStyle.Bold), Brushes.Black, x - 10, y + 8);
            }
        }

    
}
