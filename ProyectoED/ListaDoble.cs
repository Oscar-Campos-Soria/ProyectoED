using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace ProyectoED
{
    public class ListaDoble
    {
        private Nodo inicio;
        private Nodo fin;

        public ListaDoble()
        {
            inicio = null;
            fin = null;
        }

        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (inicio == null)
            {
                inicio = nuevo;
                fin = nuevo;
            }
            else
            {
                // Conectar el nuevo al final
                fin.Siguiente = nuevo;
                nuevo.Anterior = fin;

                // Mover el puntero 'fin' al nuevo nodo
                fin = nuevo;
            }
        }

        public void Dibujar(Graphics g)
        {
            if (inicio == null) return;

            Nodo actual = inicio;
            int x = 50;
            int y = 100;
            int ancho = 50;
            int distancia = 80; // Separación entre nodos

            Pen pincelNegro = new Pen(Color.Black, 2);
            pincelNegro.CustomEndCap = new AdjustableArrowCap(4, 4);

            Pen pincelRojo = new Pen(Color.Red, 2); // Para la flecha de regreso
            pincelRojo.CustomEndCap = new AdjustableArrowCap(4, 4);

            Font fuente = new Font("Arial", 14, FontStyle.Bold);
            Brush relleno = Brushes.LightGreen; // Color Verde para diferenciar

            while (actual != null)
            {
                // 1. Dibujar el Nodo (Cajita)
                actual.Rectangulo = new Rectangle(x, y, ancho, ancho);
                g.FillRectangle(relleno, actual.Rectangulo);
                g.DrawRectangle(Pens.Black, actual.Rectangulo);
                g.DrawString(actual.Dato.ToString(), fuente, Brushes.Black, x + 10, y + 12);

                // 2. Dibujar Flechas
                if (actual.Siguiente != null)
                {
                    // Flecha de IDA (Arriba, color Negro)
                    // Va de la derecha del nodo actual -> a la izquierda del siguiente
                    g.DrawLine(pincelNegro, x + ancho, y + 15, x + distancia, y + 15);

                    // Flecha de VUELTA (Abajo, color Rojo)
                    // Va de la izquierda del nodo siguiente -> a la derecha del actual
                    // (La dibujamos al revés visualmente para que la punta quede bien)
                    g.DrawLine(pincelRojo, x + distancia, y + 35, x + ancho, y + 35);
                }

                actual = actual.Siguiente;
                x += distancia;
            }
        }
    }

    
}
