using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
        public class Cola
        {
            private Nodo inicio;
            private Nodo final;

            public Cola()
            {
                inicio = null;
                final = null;
            }

            // Método para agregar a la cola (Encolar)
            public void Encolar(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (inicio == null)
                {
                    inicio = nuevo;
                    final = nuevo;
                }
                else
                {
                    // El nuevo se conecta DESPUÉS del final actual
                    final.Siguiente = nuevo;
                    // Y ahora el nuevo es el final
                    final = nuevo;
                }
            }

            // Método para eliminar (Desencolar) - Opcional por ahora
            public void Desencolar()
            {
                if (inicio != null)
                {
                    inicio = inicio.Siguiente;
                    if (inicio == null)
                    {
                        final = null;
                    }
                }
            }

            // Método para Dibujar
            public void Dibujar(Graphics g)
            {
                if (inicio == null) return;

                Nodo actual = inicio;

                // Coordenadas iniciales (Izquierda de la pantalla)
                int x = 50;
                int y = 150;
                int ancho = 50; // Tamaño de la bolita

                // Configuración de colores (Amarillo/Dorado)
                Pen pincelBorde = new Pen(Color.Black, 2);
                Brush relleno = Brushes.Gold;
                Font fuente = new Font("Arial", 14, FontStyle.Bold);
                Brush colorTexto = Brushes.Black;

                // Dibujar letrero de SALIDA
                g.DrawString("SALIDA (INICIO)", new Font("Arial", 10, FontStyle.Bold), Brushes.Gray, x, y - 20);

                while (actual != null)
                {
                    // Definir el área del nodo
                    actual.Rectangulo = new Rectangle(x, y, ancho, ancho);

                    // 1. Dibujar el círculo (o elipse)
                    g.FillEllipse(relleno, actual.Rectangulo);
                    g.DrawEllipse(pincelBorde, actual.Rectangulo);

                    // 2. Dibujar el número centrado
                    // Ajustamos un poco las coordenadas para que el texto quede en medio
                    g.DrawString(actual.Dato.ToString(), fuente, colorTexto, x + 10, y + 15);

                    // 3. Dibujar flecha hacia el que sigue en la fila (hacia la derecha)
                    if (actual.Siguiente != null)
                    {
                        Pen plumaFlecha = new Pen(Color.Black, 2);
                        // Esto crea la punta de la flecha al final de la línea
                        plumaFlecha.CustomEndCap = new AdjustableArrowCap(4, 4);

                        // Línea desde el borde derecho de este nodo hasta el borde izquierdo del siguiente
                        g.DrawLine(plumaFlecha, x + ancho, y + (ancho / 2), x + 80, y + (ancho / 2));
                    }

                    // Movernos a la derecha para el siguiente nodo
                    // x + 80 da espacio para el círculo (50) + la flecha (30)
                    actual = actual.Siguiente;
                    x += 80;
                }
            }
        }


    
}
