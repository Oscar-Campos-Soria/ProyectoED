using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace ProyectoED

{

    public partial class Form1 : Form
    {

        // VARIABLES GLOBALES PARA ORDENAMIENTO
        int[] arreglo; // Aquí guardaremos los números a ordenar
        Graphics g;    // Objeto para dibujar las barras


        // VARIABLES PARA ESTRUCTURAS DE DATOS
        ListaSimple miLista = new ListaSimple();
        ListaDoble miListaDoble = new ListaDoble(); 
        Pila miPila = new Pila(); 
        Cola miCola = new Cola();
        ArbolBinario miArbol = new ArbolBinario(); 
        ListaCircular miListaCircular = new ListaCircular();
        // Debajo de tus otras listas
        ListaDobleCircular miListaDobleCircular = new ListaDobleCircular();
        // Debajo de tus otras estructuras
        Grafo miGrafoDirigido = new Grafo(true);   // Con flechas
        Grafo miGrafoNoDirigido = new Grafo(false); // Sin flechas

        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // --- PESTAÑA 1: ALGORITMOS DE ORDENAMIENTO ---
            cmbAlgoritmos.Items.Clear();
            // Comparación
            cmbAlgoritmos.Items.Add("Burbuja (Bubble Sort)");
            cmbAlgoritmos.Items.Add("Inserción (Insertion Sort)");
            cmbAlgoritmos.Items.Add("Selección (Selection Sort)");
            cmbAlgoritmos.Items.Add("Mezcla (Merge Sort)");
            cmbAlgoritmos.Items.Add("Heap Sort");
            cmbAlgoritmos.Items.Add("Shell Sort");
            cmbAlgoritmos.Items.Add("Cocktail Shaker Sort");
            cmbAlgoritmos.Items.Add("Gnome Sort");
            // No Comparación
            cmbAlgoritmos.Items.Add("Conteo (Counting Sort)");
            cmbAlgoritmos.Items.Add("Distribución (Bucket Sort)");
            cmbAlgoritmos.Items.Add("Radix Sort");

            cmbAlgoritmos.SelectedIndex = 0; // Seleccionar el primero por defecto

            // --- PESTAÑA 2: ESTRUCTURAS DE DATOS ---
            cmbTipoEstructura.Items.Clear();
            // Lineales
            cmbTipoEstructura.Items.Add("Lista Simple");
            cmbTipoEstructura.Items.Add("Lista Circular");
            cmbTipoEstructura.Items.Add("Lista Doble");
            cmbTipoEstructura.Items.Add("Lista Doble Circular");
            cmbTipoEstructura.Items.Add("Pila (Stack)");
            cmbTipoEstructura.Items.Add("Cola (Queue)");
            // No Lineales
            cmbTipoEstructura.Items.Add("Árbol Binario");
            cmbTipoEstructura.Items.Add("Grafo Dirigido");
            cmbTipoEstructura.Items.Add("Grafo No Dirigido");

            cmbTipoEstructura.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            // 1. Obtener cuántos elementos quiere el usuario
            int cantidad = (int)nudCantidad.Value;

            // 2. Inicializar el arreglo
            arreglo = new int[cantidad];
            Random r = new Random();

            // 3. Llenar con números aleatorios (ajustados a la altura de tu PictureBox)
            int alturaMaxima = pbCanvasOrdenamiento.Height;

            for (int i = 0; i < cantidad; i++)
            {
                // Generamos nùmeros entre 10 y la altura máxima para que quepan
                arreglo[i] = r.Next(10, alturaMaxima - 10);
            }

            // 4. Dibujar
            DibujarArreglo();
        }

        // MÉTODO AUXILIAR PARA DIBUJAR (Lo usaremos mucho)
        private void DibujarArreglo()
        {
            // Crear gráficos desde el PictureBox
            g = pbCanvasOrdenamiento.CreateGraphics();

            // Limpiar pantalla (Fondo negro como en tu diseño)
            g.Clear(Color.Black);

            // Calcular ancho de cada barra
            // Si hay muchos elementos, las barras son delgadas. Si hay pocos, son gruesas.
            float anchoBarra = (float)pbCanvasOrdenamiento.Width / arreglo.Length;

            // Pincel para dibujar (Blanco o Cyan resalta bien en fondo negro)
            Brush pincel = Brushes.Cyan;

            for (int i = 0; i < arreglo.Length; i++)
            {
                // Coordenadas (X, Y, Ancho, Alto)
                // OJO: En C# la coordenada (0,0) es la esquina superior izquierda.
                // Para dibujar barras desde abajo, hay que hacer un cálculo matemático.

                float x = i * anchoBarra;
                float alto = arreglo[i];
                float y = pbCanvasOrdenamiento.Height - alto; // Para que nazca del suelo

                // Dibujar rectángulo
                g.FillRectangle(pincel, x, y, anchoBarra - 1, alto);
                // El "-1" en el ancho es para dejar un mini espacio negro entre barras
            }
        }

        private async void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (arreglo == null) return;

            // 1. Instanciamos la interfaz (Polimorfismo)
            IAlgoritmoOrdenamiento algoritmo = null;
            string seleccion = cmbAlgoritmos.SelectedItem.ToString();

            // 2. Elegimos qué clase instanciar
            switch (seleccion)
            {
                case "Burbuja (Bubble Sort)":
                    algoritmo = new BubbleSort();
                    break;

                case "Selección (Selection Sort)":
                    algoritmo = new SelectionSort();
                    break;

                case "Inserción (Insertion Sort)": // <--- Asegúrate que este texto coincida con tu ComboBox
                    algoritmo = new InsertionSort();
                    break;

                case "Heap Sort":
                    algoritmo = new HeapSort();
                    break;

                case "Shell Sort": // <--- Nuevo
                    algoritmo = new ShellSort();
                    break;

                case "Rápido (Quick Sort)":
                case "Quick Sort":
                    algoritmo = new QuickSort();
                    break;

                case "Mezcla (Merge Sort)":
                    algoritmo = new MergeSort();
                    break;

                case "Cocktail Shaker Sort": // O "Burbuja bidireccional" según lo hayas escrito
                    algoritmo = new CocktailSort();
                    break;

                case "Gnome Sort":
                    algoritmo = new GnomeSort();
                    break;

                case "Radix Sort":
                    algoritmo = new RadixSort();
                    break;



                // Más adelante agregas: case "Shell": algoritmo = new ShellSort(); break;

                default:
                    MessageBox.Show("Algoritmo aún no implementado en clase.");
                    return;
            }

            // 3. ¡Ejecutamos!
            // Pasamos el arreglo, la función de dibujar (sin paréntesis) y la velocidad.
            if (algoritmo != null)
            {
                // Bloquear botón para que no le den click dos veces
                btnOrdenar.Enabled = false;

                await algoritmo.Ordenar(arreglo, DibujarArreglo, 50);

                btnOrdenar.Enabled = true;
                MessageBox.Show("Ordenamiento finalizado.");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validar que no esté vacío
                if (string.IsNullOrEmpty(txtDato.Text)) return;

                int dato = int.Parse(txtDato.Text);

                // 2. Verificar selección del ComboBox
                string seleccion = cmbTipoEstructura.SelectedItem?.ToString();

                // --- SELECCIÓN DE ESTRUCTURA (SOLO LOGICA DE AGREGAR) ---
                if (seleccion == "Lista Simple")
                {
                    miLista.Agregar(dato);
                }
                else if (seleccion == "Lista Circular") // <--- Ya funciona
                {
                    miListaCircular.Agregar(dato);
                }
                else if (seleccion == "Listas Dobles" || seleccion == "Lista Doble")
                {
                    miListaDoble.Agregar(dato);
                }
                else if (seleccion == "Pila (Stack)")
                {
                    miPila.Push(dato);
                }
                else if (seleccion == "Cola (Queue)")
                {
                    miCola.Encolar(dato);
                }
                else if (seleccion == "Árbol Binario" || seleccion == "Arbol Binario")
                {
                    miArbol.Insertar(dato);
                }
                else if (seleccion == "Lista Doble Circular")
                {
                    miListaDobleCircular.Agregar(dato);
                }
                else if (seleccion == "Grafo Dirigido")
                {
                    miGrafoDirigido.AgregarVertice(dato);
                }
                else if (seleccion == "Grafo No Dirigido")
                {
                    miGrafoNoDirigido.AgregarVertice(dato);
                }
                else
                {
                    MessageBox.Show($"Estructura '{seleccion}' no implementada aún.");
                }

                // -----------------------------------------------------------

                // 3. Limpiar la caja de texto y poner el cursor ahí de nuevo
                txtDato.Clear();
                txtDato.Focus();

                // 4. IMPORTANTE: Esto le dice a la computadora "¡Ve al evento Paint y dibuja todo de nuevo!"
                pbCanvasEstructuras.Invalidate();
            }
            catch
            {
                MessageBox.Show("Ingresa un número válido.");
            }
        }

        private void pbCanvasEstructuras_Paint(object sender, PaintEventArgs e)
        {// Limpiar fondo blanco
            e.Graphics.Clear(Color.White);
            // Activar suavizado para que se vea bonito
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            string seleccion = cmbTipoEstructura.SelectedItem?.ToString();

            // --- ZONA DE DIBUJO ---
            if (seleccion == "Lista Simple")
            {
                miLista.Dibujar(e.Graphics);
            }
            else if (seleccion == "Lista Circular") // <--- AQUI DIBUJAMOS LA CIRCULAR
            {
                miListaCircular.Dibujar(e.Graphics);
            }
            else if (seleccion == "Listas Dobles" || seleccion == "Lista Doble")
            {
                miListaDoble.Dibujar(e.Graphics);
            }
            else if (seleccion == "Pila (Stack)")
            {
                miPila.Dibujar(e.Graphics);
            }
            else if (seleccion == "Cola (Queue)")
            {
                miCola.Dibujar(e.Graphics);
            }
            else if (seleccion == "Árbol Binario" || seleccion == "Arbol Binario")
            {
                // Pasamos el ancho para centrar el árbol
                miArbol.Dibujar(e.Graphics, pbCanvasEstructuras.Width);
            }
            else if (seleccion == "Lista Doble Circular")
            {
                miListaDobleCircular.Dibujar(e.Graphics);
            }
            // ... tus otros else if ...
            else if (seleccion == "Grafo Dirigido")
            {
                miGrafoDirigido.Dibujar(e.Graphics);
            }
            else if (seleccion == "Grafo No Dirigido")
            {
                miGrafoNoDirigido.Dibujar(e.Graphics);
            }
        }



        private void pbCanvasEstructuras_Click(object sender, EventArgs e)
        {

        }
    }
}






