namespace ProyectoED
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            pbCanvasOrdenamiento = new PictureBox();
            panel1 = new Panel();
            tbVelocidad = new TrackBar();
            btnOrdenar = new Button();
            btnGenerar = new Button();
            nudCantidad = new NumericUpDown();
            label2 = new Label();
            cmbAlgoritmos = new ComboBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            pbCanvasEstructuras = new PictureBox();
            panel2 = new Panel();
            txtLog = new RichTextBox();
            groupBox2 = new GroupBox();
            cmbRecorridos = new ComboBox();
            label3 = new Label();
            btnBuscar = new Button();
            btnEliminar = new Button();
            btnAgregar = new Button();
            txtDato = new TextBox();
            groupBox1 = new GroupBox();
            cmbTipoEstructura = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCanvasOrdenamiento).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbVelocidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCanvasEstructuras).BeginInit();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(767, 352);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(pbCanvasOrdenamiento);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(759, 324);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Algoritmos de Ordenamiento";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // pbCanvasOrdenamiento
            // 
            pbCanvasOrdenamiento.BackColor = Color.Black;
            pbCanvasOrdenamiento.Dock = DockStyle.Fill;
            pbCanvasOrdenamiento.Location = new Point(3, 75);
            pbCanvasOrdenamiento.Name = "pbCanvasOrdenamiento";
            pbCanvasOrdenamiento.Size = new Size(753, 246);
            pbCanvasOrdenamiento.TabIndex = 1;
            pbCanvasOrdenamiento.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(tbVelocidad);
            panel1.Controls.Add(btnOrdenar);
            panel1.Controls.Add(btnGenerar);
            panel1.Controls.Add(nudCantidad);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cmbAlgoritmos);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(753, 72);
            panel1.TabIndex = 0;
            // 
            // tbVelocidad
            // 
            tbVelocidad.Location = new Point(377, 12);
            tbVelocidad.Name = "tbVelocidad";
            tbVelocidad.Size = new Size(104, 45);
            tbVelocidad.TabIndex = 6;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Location = new Point(296, 31);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(75, 23);
            btnOrdenar.TabIndex = 5;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = true;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(215, 30);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(75, 23);
            btnGenerar.TabIndex = 4;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(130, 31);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(79, 23);
            nudCantidad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 12);
            label2.Name = "label2";
            label2.Size = new Size(79, 15);
            label2.TabIndex = 2;
            label2.Text = "N° Elementos";
            // 
            // cmbAlgoritmos
            // 
            cmbAlgoritmos.FormattingEnabled = true;
            cmbAlgoritmos.Location = new Point(0, 30);
            cmbAlgoritmos.Name = "cmbAlgoritmos";
            cmbAlgoritmos.Size = new Size(121, 23);
            cmbAlgoritmos.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 12);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "Algoritmo";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(pbCanvasEstructuras);
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(759, 324);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Estructuras de Datos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // pbCanvasEstructuras
            // 
            pbCanvasEstructuras.BackColor = Color.White;
            pbCanvasEstructuras.Dock = DockStyle.Fill;
            pbCanvasEstructuras.Location = new Point(262, 3);
            pbCanvasEstructuras.Name = "pbCanvasEstructuras";
            pbCanvasEstructuras.Size = new Size(494, 318);
            pbCanvasEstructuras.TabIndex = 1;
            pbCanvasEstructuras.TabStop = false;
            pbCanvasEstructuras.Click += pbCanvasEstructuras_Click;
            pbCanvasEstructuras.Paint += pbCanvasEstructuras_Paint;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtLog);
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(259, 318);
            panel2.TabIndex = 0;
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Bottom;
            txtLog.Location = new Point(0, 247);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(259, 71);
            txtLog.TabIndex = 2;
            txtLog.Text = "";
            txtLog.TextChanged += richTextBox1_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbRecorridos);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(btnBuscar);
            groupBox2.Controls.Add(btnEliminar);
            groupBox2.Controls.Add(btnAgregar);
            groupBox2.Controls.Add(txtDato);
            groupBox2.Location = new Point(3, 93);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(253, 132);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Operaciones";
            // 
            // cmbRecorridos
            // 
            cmbRecorridos.FormattingEnabled = true;
            cmbRecorridos.Location = new Point(6, 94);
            cmbRecorridos.Name = "cmbRecorridos";
            cmbRecorridos.Size = new Size(121, 23);
            cmbRecorridos.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 76);
            label3.Name = "label3";
            label3.Size = new Size(182, 15);
            label3.TabIndex = 4;
            label3.Text = "Recorridos (Solo Árboles/Grafos):";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(140, 50);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(179, 22);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(60, 23);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(112, 21);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(61, 23);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtDato
            // 
            txtDato.Location = new Point(6, 22);
            txtDato.Name = "txtDato";
            txtDato.Size = new Size(100, 23);
            txtDato.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbTipoEstructura);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(256, 84);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "TipoDeEstructura";
            // 
            // cmbTipoEstructura
            // 
            cmbTipoEstructura.FormattingEnabled = true;
            cmbTipoEstructura.Items.AddRange(new object[] { "Listas simples", "Dobles", "Pilas", "Colas", "Arboles", "Grafos" });
            cmbTipoEstructura.Location = new Point(6, 22);
            cmbTipoEstructura.Name = "cmbTipoEstructura";
            cmbTipoEstructura.Size = new Size(121, 23);
            cmbTipoEstructura.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbCanvasOrdenamiento).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbVelocidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbCanvasEstructuras).EndInit();
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Panel panel1;
        private Label label2;
        private ComboBox cmbAlgoritmos;
        private Label label1;
        private TabPage tabPage2;
        private PictureBox pbCanvasOrdenamiento;
        private TrackBar tbVelocidad;
        private Button btnOrdenar;
        private Button btnGenerar;
        private NumericUpDown nudCantidad;
        private Panel panel2;
        private GroupBox groupBox1;
        private ComboBox cmbTipoEstructura;
        private GroupBox groupBox2;
        private Button btnAgregar;
        private TextBox txtDato;
        private PictureBox pbCanvasEstructuras;
        private ComboBox cmbRecorridos;
        private Label label3;
        private Button btnBuscar;
        private Button btnEliminar;
        private RichTextBox txtLog;
    }
}
