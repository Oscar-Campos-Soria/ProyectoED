using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;

namespace ProyectoED
{
    
        public class Grafo
        {
            // Clase auxiliar para guardar el nodo y su posición
            public class Vertice
            {
                public int Dato;
                public Point Posicion;
                public Vertice(int dato, Point pos)
                {
                    Dato = dato;
                    Posicion = pos;
                }
            }

            // Clase auxiliar para la conexión (Arista)
            public class Arista
            {
                public Vertice Origen;
                public Vertice Destino;
                public Arista(Vertice a, Vertice b)
                {
                    Origen = a;
                    Destino = b;
                }
            }

            private List<Vertice> vertices;
            private List<Arista> aristas;
            private bool esDirigido; // True = Flechas, False = Rayas
            private Random random;

            // CONSTRUCTOR
            public Grafo(bool dirigido)
            {
                esDirigido = dirigido;
                vertices = new List<Vertice>();
                aristas = new List<Arista>();
                random = new Random();
            }

            public void AgregarVertice(int dato)
            {
                // 1. Generar posición aleatoria (evitando los bordes muy pegados)
                int x = random.Next(50, 600);
                int y = random.Next(50, 300);

                Vertice nuevo = new Vertice(dato, new Point(x, y));

                // 2. Crear conexión automática (Para que no queden flotando solos)
                // Si ya hay nodos, conectamos este nuevo con el último que se agregó.
                if (vertices.Count > 0)
                {
                    Vertice ultimo = vertices.Last();
                    aristas.Add(new Arista(ultimo, nuevo));
                }

                vertices.Add(nuevo);
            }

            public void Dibujar(Graphics g)
            {
                // Configuración de pinceles
                Pen lapizLinea = new Pen(Color.Black, 2);
                Pen lapizFlecha = new Pen(Color.Black, 2);
                lapizFlecha.CustomEndCap = new AdjustableArrowCap(4, 4); // Punta de flecha

                Font fuente = new Font("Arial", 12, FontStyle.Bold);
                Brush relleno = esDirigido ? Brushes.LightSalmon : Brushes.SkyBlue; // Diferente color para distinguir

                // 1. DIBUJAR ARISTAS (Líneas) PRIMERO
                // Se dibujan antes para que queden "detrás" de las bolitas
                foreach (var arista in aristas)
                {
                    if (esDirigido)
                    {
                        // Dibujar flecha (Dirigido)
                        // Ajustamos un poco para que la flecha no quede tapada por el círculo
                        AjustarLinea(g, lapizFlecha, arista.Origen.Posicion, arista.Destino.Posicion);
                    }
                    else
                    {
                        // Dibujar línea simple (No Dirigido)
                        g.DrawLine(lapizLinea, arista.Origen.Posicion, arista.Destino.Posicion);
                    }
                }

                // 2. DIBUJAR VÉRTICES (Nodos)
                foreach (var v in vertices)
                {
                    Rectangle rect = new Rectangle(v.Posicion.X - 15, v.Posicion.Y - 15, 30, 30);
                    g.FillEllipse(relleno, rect);
                    g.DrawEllipse(Pens.Black, rect);

                    // Centrar texto
                    g.DrawString(v.Dato.ToString(), fuente, Brushes.Black, v.Posicion.X - 10, v.Posicion.Y - 8);
                }
            }

            // Método auxiliar para que la flecha no entre hasta el centro del círculo, sino que toque el borde
            private void AjustarLinea(Graphics g, Pen p, Point p1, Point p2)
            {
                // Matemática simple para detener la línea antes de llegar al centro
                float angle = (float)Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
                float dist = 15; // Radio del nodo

                float xEnd = p2.X - dist * (float)Math.Cos(angle);
                float yEnd = p2.Y - dist * (float)Math.Sin(angle);

                g.DrawLine(p, p1.X, p1.Y, xEnd, yEnd);
            }
        }
   
}
