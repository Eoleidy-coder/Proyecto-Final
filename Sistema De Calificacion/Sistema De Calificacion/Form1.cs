namespace Sistema_De_Calificacion
{
    public partial class Form1 : Form
    {
        List<Estudiante> lista = new List<Estudiante>();

        public Form1()
        {
            InitializeComponent();
        }

        // CLASE
        public class Estudiante
        {
            public string Matricula { get; set; }
            public string Nombre { get; set; }
            public string Materia { get; set; }
            public double Cal1 { get; set; }
            public double Cal2 { get; set; }
            public double Cal3 { get; set; }
            public double Cal4 { get; set; }
            public double Examen { get; set; }

            public double Promedio => (Cal1 + Cal2 + Cal3 + Cal4) / 4;
            public double Total => (Promedio * 0.7) + (Examen * 0.3);

            public string Clasificacion
            {
                get
                {
                    if (Total >= 90) return "A";
                    else if (Total >= 80) return "B";
                    else if (Total >= 70) return "C";
                    else return "F";
                }
            }

            public string Estado => Total >= 70 ? "Aprobado" : "Reprobado";
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        // AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lista.Any(x => x.Matricula == txtMatricula.Text))
                {
                    MessageBox.Show("Matrícula duplicada");
                    return;
                }

                double c1 = double.Parse(txtCal1.Text);
                double c2 = double.Parse(txtCal2.Text);
                double c3 = double.Parse(txtCal3.Text);
                double c4 = double.Parse(txtCal4.Text);
                double ex = double.Parse(txtExamen.Text);

                if (c1 < 0 || c1 > 100 || c2 < 0 || c2 > 100 ||
                    c3 < 0 || c3 > 100 || c4 < 0 || c4 > 100 || ex < 0 || ex > 100)
                {
                    MessageBox.Show("Notas inválidas");
                    return;
                }

                lista.Add(new Estudiante
                {
                    Matricula = txtMatricula.Text,
                    Nombre = txtNombre.Text,
                    Materia = txtMateria.Text,
                    Cal1 = c1,
                    Cal2 = c2,
                    Cal3 = c3,
                    Cal4 = c4,
                    Examen = ex
                });

                MessageBox.Show("Agregado");
                Limpiar();
                Mostrar();
            }
            catch
            {
                MessageBox.Show("Error en datos");
            }
        }

        // MOSTRAR
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            Mostrar();
        }

        void Mostrar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista;
        }

        // ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            var est = lista.FirstOrDefault(x => x.Matricula == txtMatricula.Text);

            if (est == null)
            {
                MessageBox.Show("No existe");
                return;
            }

            try
            {
                est.Nombre = txtNombre.Text;
                est.Materia = txtMateria.Text;
                est.Cal1 = double.Parse(txtCal1.Text);
                est.Cal2 = double.Parse(txtCal2.Text);
                est.Cal3 = double.Parse(txtCal3.Text);
                est.Cal4 = double.Parse(txtCal4.Text);
                est.Examen = double.Parse(txtExamen.Text);

                MessageBox.Show("Actualizado");
                Mostrar();
            }
            catch
            {
                MessageBox.Show("Error al actualizar");
            }
        }

        // ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var est = lista.FirstOrDefault(x => x.Matricula == txtMatricula.Text);

            if (est != null)
            {
                lista.Remove(est);
                MessageBox.Show("Eliminado");
                Mostrar();
            }
            else
            {
                MessageBox.Show("No encontrado");
            }
        }

        // EXPORTAR
        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("estudiantes.csv"))
                {
                    sw.WriteLine("Matricula,Nombre,Materia,Total,Clasificacion,Estado");

                    foreach (var e1 in lista)
                    {
                        sw.WriteLine($"{e1.Matricula},{e1.Nombre},{e1.Materia},{e1.Total},{e1.Clasificacion},{e1.Estado}");
                    }
                }

                MessageBox.Show("Exportado");
            }
            catch
            {
                MessageBox.Show("Error al exportar");
            }
        }

        // SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // CLICK EN TABLA
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dataGridView1.Rows[e.RowIndex];

                txtMatricula.Text = fila.Cells["Matricula"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtMateria.Text = fila.Cells["Materia"].Value.ToString();
                txtCal1.Text = fila.Cells["Cal1"].Value.ToString();
                txtCal2.Text = fila.Cells["Cal2"].Value.ToString();
                txtCal3.Text = fila.Cells["Cal3"].Value.ToString();
                txtCal4.Text = fila.Cells["Cal4"].Value.ToString();
                txtExamen.Text = fila.Cells["Examen"].Value.ToString();
            }
        }

        // LIMPIAR
        void Limpiar()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtMateria.Clear();
            txtCal1.Clear();
            txtCal2.Clear();
            txtCal3.Clear();
            txtCal4.Clear();
            txtExamen.Clear();
        }
    }
}