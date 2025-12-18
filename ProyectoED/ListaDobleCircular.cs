using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoED
{
    
        public class ListaDobleCircular
        {
            private Nodo cabeza;

            public ListaDobleCircular()
            {
                cabeza = null;
            }

            public void Agregar(int dato)
            {
                Nodo nuevo = new Nodo(dato);

                if (cabeza == null)
                {
                    cabeza = nuevo;
                    cabeza.Siguiente = cabeza;
                    cabeza.Anterior = cabeza;
                }
                else
                {
                    Nodo ultimo = cabeza.Anterior; // En una doble circular, el anterior a la cabeza es el último

                    // Configuramos los enlaces del nuevo nodo
                    nuevo.Siguiente = cabeza;
                    nuevo.Anterior = ultimo;

                    // Ajustamos los enlaces de los vecinos
                    ultimo.Siguiente = nuevo;
                    cabeza.Anterior = nuevo;
                }
            }

            public void Dibujar(Graphics g)
            {
                if (cabeza == null) return;

                Nodo actual = cabeza;
                int x = 50;
                int y = 150;
                int ancho = 50;
                int distancia = 90; // Más espacio para las flechas dobles

                Pen pincelIda = new Pen(Color.Black, 2);
                pincelIda.CustomEndCap = new AdjustableArrowCap(4, 4);

                Pen pincelVuelta = new Pen(Color.Red, 2);
                pincelVuelta.CustomEndCap = new AdjustableArrowCap(4, 4);

                Font fuente = new Font("Arial", 14, FontStyle.Bold);
                Brush relleno = Brushes.Gold; // Color Dorado

                do
                {
                    // 1. Dibujar Nodo
                    actual.Rectangulo = new Rectangle(x, y, ancho, ancho);
                    g.FillEllipse(relleno, actual.Rectangulo); // Redondo para variar
                    g.DrawEllipse(Pens.Black, actual.Rectangulo);
                    g.DrawString(actual.Dato.ToString(), fuente, Brushes.Black, x + 10, y + 15);

                    // 2. Dibujar Flechas entre nodos
                    if (actual.Siguiente != cabeza)
                    {
                        // Ida (Arriba)
                        g.DrawLine(pincelIda, x + ancho, y + 15, x + distancia, y + 15);
                        // Vuelta (Abajo)
                        g.DrawLine(pincelVuelta, x + distancia, y + 35, x + ancho, y + 35);
                    }
                    else
                    {
                        // --- CIERRE DEL CICLO (Curvas largas) ---

                        // Curva de IDA (Último -> Primero) - Por arriba
                        Pen pCierreIda = new Pen(Color.Black, 2);
                        pCierreIda.CustomEndCap = new AdjustableArrowCap(4, 4);
                        pCierreIda.DashStyle = DashStyle.Dash;

                        g.DrawBezier(pCierreIda,
                            new Point(x + 25, y),              // Inicio (Arriba del último)
                            new Point(x, y - 60),              // Control 1 (Arriba)
                            new Point(50, y - 60),             // Control 2 (Arriba inicio)
                            new Point(50 + 25, y));            // Fin (Arriba del primero)

                        // Curva de VUELTA (Primero -> Último) - Por abajo
                        Pen pCierreVuelta = new Pen(Color.Red, 2);
                        pCierreVuelta.CustomEndCap = new AdjustableArrowCap(4, 4);
                        pCierreVuelta.DashStyle = DashStyle.Dash;

                        g.DrawBezier(pCierreVuelta,
                            new Point(50 + 25, y + ancho),     // Inicio (Abajo del primero)
                            new Point(50, y + ancho + 60),     // Control 1
                            new Point(x, y + ancho + 60),      // Control 2
                            new Point(x + 25, y + ancho));     // Fin (Abajo del último)
                    }

                    actual = actual.Siguiente;
                    x += distancia;

                } while (actual != cabeza);
            }
        }

    
}
