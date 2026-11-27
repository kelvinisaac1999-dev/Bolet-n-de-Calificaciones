using System.Globalization;



namespace BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        // Constantes requeridas por las reglas del cálculo (evitando números mágicos)
        private const int CANTIDAD_PERIODOS = 4;
        private const double NOTA_APROBACION = 70.0;
        private const double NOTA_RECUPERACION = 60.0;
        private const double NOTA_MINIMA = 0.0;
        private const double NOTA_MAXIMA = 100.0;

        // Variables a nivel de formulario (contadores y acumuladores)
        private int cantidadAsignaturas = 0;
        private double sumaPromedios = 0.0;
        private int aprobadas = 0;
        private int enRecuperacion = 0;
        private int reprobadas = 0;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Evento Load del formulario: carga las asignaturas y deja el formulario en su estado inicial
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAsignatura.Items.Clear();
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");

            LimpiarFormularioCompleto();
        }

        // Evento Click del botón Registrar asignatura: valida entradas, calcula promedio/situación y actualiza el boletín
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Validar nombre del estudiante
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del estudiante.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            // 2. Validar selección de tanda
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar una tanda (Matutina o Vespertina).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Validar selección de asignatura
            if (cmbAsignatura.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una asignatura.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            // 4. Validar las 4 calificaciones (numéricas y entre 0 y 100)
            if (!LeerCalificacion(txtP1, "P1", out double p1) ||
                !LeerCalificacion(txtP2, "P2", out double p2) ||
                !LeerCalificacion(txtP3, "P3", out double p3) ||
                !LeerCalificacion(txtP4, "P4", out double p4))
            {
                return;
            }

            // Calcular promedio de los 4 períodos
            double promedio = (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;

            // Determinar situación de la asignatura según asistencia mínima (80%) y promedio
            string situacionAsignatura;
            if (!chkAsistencia.Checked)
            {
                situacionAsignatura = "Reprobada por asistencia";
                reprobadas++;
            }
            else if (promedio >= NOTA_APROBACION)
            {
                situacionAsignatura = "Aprobada";
                aprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacionAsignatura = "En recuperación";
                enRecuperacion++;
            }
            else
            {
                situacionAsignatura = "Reprobada";
                reprobadas++;
            }

            // Actualizar acumuladores y agregar línea al ListBox
            cantidadAsignaturas++;
            sumaPromedios += promedio;

            string asignatura = cmbAsignatura.SelectedItem.ToString();
            string lineaBoletin = $"{asignatura} · {promedio.ToString("0.00", CultureInfo.InvariantCulture)} · {situacionAsignatura}";
            lstBoletin.Items.Add(lineaBoletin);

            // Preparar campos para registrar otra asignatura manteniendo datos del estudiante y tanda
            LimpiarCamposAsignatura();
        }

        // Evento Click del botón Mostrar resumen: calcula el promedio general y la situación general del estudiante
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (cantidadAsignaturas == 0)
            {
                MessageBox.Show("No hay asignaturas registradas para mostrar el resumen.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double promedioGeneral = sumaPromedios / cantidadAsignaturas;

            string situacionGeneral;
            if (reprobadas > 0)
            {
                situacionGeneral = "Tiene asignaturas reprobadas";
            }
            else if (enRecuperacion > 0)
            {
                situacionGeneral = "Tiene asignaturas en recuperación";
            }
            else
            {
                situacionGeneral = "Aprobó todas las asignaturas";
            }

            lblPromedioGeneral.Text = promedioGeneral.ToString("0.00", CultureInfo.InvariantCulture);
            lblAprobadas.Text = aprobadas.ToString();
            lblRecuperacion.Text = enRecuperacion.ToString();
            lblReprobadas.Text = reprobadas.ToString();
            lblSituacion.Text = situacionGeneral;
        }

        // Evento Click del botón Limpiar: reinicia todos los campos, listas, resúmenes y acumuladores
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormularioCompleto();
        }

        // Evento Click del botón Salir: cierra la aplicación
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Método auxiliar para validar y convertir una calificación del TextBox
        private bool LeerCalificacion(TextBox txt, string nombrePeriodo, out double nota)
        {
            nota = 0;
            string texto = txt.Text.Trim().Replace(',', '.');

            if (!double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out nota) ||
                nota < NOTA_MINIMA || nota > NOTA_MAXIMA)
            {
                MessageBox.Show($"La calificación de {nombrePeriodo} debe ser un número entre {NOTA_MINIMA} y {NOTA_MAXIMA}.",
                    "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt.Focus();
                txt.SelectAll();
                return false;
            }

            return true;
        }

        // Limpia únicamente los controles de registro de asignatura
        private void LimpiarCamposAsignatura()
        {
            cmbAsignatura.SelectedIndex = -1;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = false;
            cmbAsignatura.Focus();
        }

        // Restaura todo el formulario y las variables acumuladoras como al iniciar
        private void LimpiarFormularioCompleto()
        {
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            LimpiarCamposAsignatura();
            lstBoletin.Items.Clear();

            cantidadAsignaturas = 0;
            sumaPromedios = 0.0;
            aprobadas = 0;
            enRecuperacion = 0;
            reprobadas = 0;

            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "-";

            txtEstudiante.Focus();
        }

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            rdbVespertina = new RadioButton();
            rdbMatutina = new RadioButton();
            label3 = new Label();
            txtEstudiante = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnRegistrar = new Button();
            chkAsistencia = new CheckBox();
            txtP4 = new TextBox();
            txtP3 = new TextBox();
            txtP2 = new TextBox();
            txtP1 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cmbAsignatura = new ComboBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            lstBoletin = new ListBox();
            groupBox4 = new GroupBox();
            lblSituacion = new Label();
            lblAprobadas = new Label();
            lblRecuperacion = new Label();
            lblReprobadas = new Label();
            lblPromedioGeneral = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbVespertina);
            groupBox1.Controls.Add(rdbMatutina);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtEstudiante);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(46, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(483, 176);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Estudiante";
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Location = new Point(257, 111);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(131, 26);
            rdbVespertina.TabIndex = 5;
            rdbVespertina.TabStop = true;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Location = new Point(110, 111);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(111, 26);
            rdbMatutina.TabIndex = 4;
            rdbMatutina.TabStop = true;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 113);
            label3.Name = "label3";
            label3.Size = new Size(73, 22);
            label3.TabIndex = 3;
            label3.Text = "Tanda:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(110, 47);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(325, 28);
            txtEstudiante.TabIndex = 1;
            txtEstudiante.TextChanged += txtEstudiante_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 47);
            label1.Name = "label1";
            label1.Size = new Size(85, 22);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Controls.Add(chkAsistencia);
            groupBox2.Controls.Add(txtP4);
            groupBox2.Controls.Add(txtP3);
            groupBox2.Controls.Add(txtP2);
            groupBox2.Controls.Add(txtP1);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(cmbAsignatura);
            groupBox2.Controls.Add(label2);
            groupBox2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(46, 233);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(483, 349);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registro de asignatura";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(10, 275);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(452, 63);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar Asignatura";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Location = new Point(6, 232);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(348, 26);
            chkAsistencia.TabIndex = 13;
            chkAsistencia.Text = "Cumple la asistencia minima (80%)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // txtP4
            // 
            txtP4.BorderStyle = BorderStyle.FixedSingle;
            txtP4.Location = new Point(329, 181);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(86, 28);
            txtP4.TabIndex = 12;
            // 
            // txtP3
            // 
            txtP3.BorderStyle = BorderStyle.FixedSingle;
            txtP3.Location = new Point(220, 181);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(86, 28);
            txtP3.TabIndex = 11;
            // 
            // txtP2
            // 
            txtP2.BorderStyle = BorderStyle.FixedSingle;
            txtP2.Location = new Point(110, 181);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(86, 28);
            txtP2.TabIndex = 10;
            // 
            // txtP1
            // 
            txtP1.BorderStyle = BorderStyle.FixedSingle;
            txtP1.Location = new Point(6, 181);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(86, 28);
            txtP1.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Light", 9F);
            label8.Location = new Point(354, 153);
            label8.Name = "label8";
            label8.Size = new Size(32, 25);
            label8.TabIndex = 8;
            label8.Text = "P4";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Light", 9F);
            label7.Location = new Point(245, 153);
            label7.Name = "label7";
            label7.Size = new Size(31, 25);
            label7.TabIndex = 7;
            label7.Text = "P3";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 107);
            label6.Name = "label6";
            label6.Size = new Size(332, 22);
            label6.TabIndex = 6;
            label6.Text = "Calificaciones por Periodo (0 a100):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Light", 9F);
            label5.Location = new Point(31, 153);
            label5.Name = "label5";
            label5.Size = new Size(28, 25);
            label5.TabIndex = 5;
            label5.Text = "P1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Light", 9F);
            label4.Location = new Point(138, 153);
            label4.Name = "label4";
            label4.Size = new Size(31, 25);
            label4.TabIndex = 4;
            label4.Text = "P2";
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Location = new Point(129, 42);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(323, 30);
            cmbAsignatura.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 42);
            label2.Name = "label2";
            label2.Size = new Size(112, 22);
            label2.TabIndex = 2;
            label2.Text = "Asignatura:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstBoletin);
            groupBox3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            groupBox3.Location = new Point(573, 38);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(503, 262);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Boletin del estudiante";
            // 
            // lstBoletin
            // 
            lstBoletin.FormattingEnabled = true;
            lstBoletin.Location = new Point(9, 30);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(472, 202);
            lstBoletin.TabIndex = 0;
            lstBoletin.SelectedIndexChanged += lstBoletin_SelectedIndexChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblSituacion);
            groupBox4.Controls.Add(lblAprobadas);
            groupBox4.Controls.Add(lblRecuperacion);
            groupBox4.Controls.Add(lblReprobadas);
            groupBox4.Controls.Add(lblPromedioGeneral);
            groupBox4.Controls.Add(label13);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label9);
            groupBox4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            groupBox4.Location = new Point(573, 306);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(503, 276);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumen";
            // 
            // lblSituacion
            // 
            lblSituacion.AutoSize = true;
            lblSituacion.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSituacion.Location = new Point(101, 180);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(99, 22);
            lblSituacion.TabIndex = 9;
            lblSituacion.Text = "Situacion:";
            // 
            // lblAprobadas
            // 
            lblAprobadas.AutoSize = true;
            lblAprobadas.Location = new Point(335, 70);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(112, 22);
            lblAprobadas.TabIndex = 8;
            lblAprobadas.Text = "Aprobadas:";
            // 
            // lblRecuperacion
            // 
            lblRecuperacion.AutoSize = true;
            lblRecuperacion.Location = new Point(335, 108);
            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Size = new Size(162, 22);
            lblRecuperacion.TabIndex = 7;
            lblRecuperacion.Text = "En recuperacion:";
            // 
            // lblReprobadas
            // 
            lblReprobadas.AutoSize = true;
            lblReprobadas.Location = new Point(335, 143);
            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Size = new Size(124, 22);
            lblReprobadas.TabIndex = 6;
            lblReprobadas.Text = "Reprobadas:";
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Location = new Point(335, 34);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(177, 22);
            lblPromedioGeneral.TabIndex = 5;
            lblPromedioGeneral.Text = "Promedio General:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 9F);
            label13.Location = new Point(9, 180);
            label13.Name = "label13";
            label13.Size = new Size(89, 22);
            label13.TabIndex = 4;
            label13.Text = "Situacion:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 9F);
            label12.Location = new Point(9, 70);
            label12.Name = "label12";
            label12.Size = new Size(102, 22);
            label12.TabIndex = 3;
            label12.Text = "Aprobadas:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 9F);
            label11.Location = new Point(9, 108);
            label11.Name = "label11";
            label11.Size = new Size(146, 22);
            label11.TabIndex = 2;
            label11.Text = "En recuperacion:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 9F);
            label10.Location = new Point(9, 143);
            label10.Name = "label10";
            label10.Size = new Size(113, 22);
            label10.TabIndex = 1;
            label10.Text = "Reprobadas:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 9F);
            label9.Location = new Point(9, 34);
            label9.Name = "label9";
            label9.Size = new Size(160, 22);
            label9.TabIndex = 0;
            label9.Text = "Promedio General:";
            // 
            // btnResumen
            // 
            btnResumen.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnResumen.Location = new Point(67, 598);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(340, 49);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Mostrar Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(413, 598);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(327, 49);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnSalir.Location = new Point(746, 598);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(320, 49);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            ClientSize = new Size(1084, 659);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Boletin de Calificaciones ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);

        }

        private GroupBox groupBox1;
        private RadioButton rdbVespertina;
        private RadioButton rdbMatutina;
        private Label label3;
        private TextBox txtEstudiante;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private CheckBox chkAsistencia;
        private TextBox txtP4;
        private TextBox txtP3;
        private TextBox txtP2;
        private TextBox txtP1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cmbAsignatura;
        private Button btnRegistrar;
        private ListBox lstBoletin;
        private Label label9;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private Label lblSituacion;
        private Label lblAprobadas;
        private Label lblRecuperacion;
        private Label lblReprobadas;
        private Label lblPromedioGeneral;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;

        private void lstBoletin_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtEstudiante_TextChanged(object sender, EventArgs e)
        {

        }
    }
}




















