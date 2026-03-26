namespace Sistema_De_Calificacion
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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            txtNombre = new TextBox();
            txtCal3 = new TextBox();
            txtExamen = new TextBox();
            txtMateria = new TextBox();
            txtCal1 = new TextBox();
            txtCal4 = new TextBox();
            txtMatricula = new TextBox();
            txtCal2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lblNombre = new Label();
            lblMatricula = new Label();
            lblMateria = new Label();
            lblCal1 = new Label();
            lblCal2 = new Label();
            lblCal3 = new Label();
            lblCal4 = new Label();
            lblExamen = new Label();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnExportar = new Button();
            btnActualizar = new Button();
            btnMostrar = new Button();
            btnSalir = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(102, 128);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(330, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtCal3
            // 
            txtCal3.Location = new Point(406, 181);
            txtCal3.Name = "txtCal3";
            txtCal3.Size = new Size(85, 31);
            txtCal3.TabIndex = 2;
            // 
            // txtExamen
            // 
            txtExamen.Location = new Point(807, 181);
            txtExamen.Name = "txtExamen";
            txtExamen.Size = new Size(75, 31);
            txtExamen.TabIndex = 3;
            // 
            // txtMateria
            // 
            txtMateria.Location = new Point(798, 125);
            txtMateria.Name = "txtMateria";
            txtMateria.Size = new Size(150, 31);
            txtMateria.TabIndex = 4;
            // 
            // txtCal1
            // 
            txtCal1.Location = new Point(90, 181);
            txtCal1.Name = "txtCal1";
            txtCal1.Size = new Size(83, 31);
            txtCal1.TabIndex = 5;
            // 
            // txtCal4
            // 
            txtCal4.Location = new Point(572, 181);
            txtCal4.Name = "txtCal4";
            txtCal4.Size = new Size(85, 31);
            txtCal4.TabIndex = 6;
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(541, 125);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(150, 31);
            txtMatricula.TabIndex = 7;
            // 
            // txtCal2
            // 
            txtCal2.Location = new Point(253, 181);
            txtCal2.Name = "txtCal2";
            txtCal2.Size = new Size(85, 31);
            txtCal2.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(248, 22);
            label1.Name = "label1";
            label1.Size = new Size(499, 43);
            label1.TabIndex = 9;
            label1.Text = "SISTEMA DE CALIFICACION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 86);
            label2.Name = "label2";
            label2.Size = new Size(186, 25);
            label2.TabIndex = 10;
            label2.Text = "Datos Del Estudiante";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(17, 132);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(81, 25);
            lblNombre.TabIndex = 11;
            lblNombre.Text = "Nombre";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatricula.Location = new Point(451, 128);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(90, 25);
            lblMatricula.TabIndex = 12;
            lblMatricula.Text = "Matricula";
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMateria.Location = new Point(721, 128);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(76, 25);
            lblMateria.TabIndex = 13;
            lblMateria.Text = "Materia";
            // 
            // lblCal1
            // 
            lblCal1.AutoSize = true;
            lblCal1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCal1.Location = new Point(38, 187);
            lblCal1.Name = "lblCal1";
            lblCal1.Size = new Size(44, 25);
            lblCal1.TabIndex = 14;
            lblCal1.Text = "Cal1";
            // 
            // lblCal2
            // 
            lblCal2.AutoSize = true;
            lblCal2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCal2.Location = new Point(189, 181);
            lblCal2.Name = "lblCal2";
            lblCal2.Size = new Size(47, 25);
            lblCal2.TabIndex = 15;
            lblCal2.Text = "Cal2";
            // 
            // lblCal3
            // 
            lblCal3.AutoSize = true;
            lblCal3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCal3.Location = new Point(344, 181);
            lblCal3.Name = "lblCal3";
            lblCal3.Size = new Size(47, 25);
            lblCal3.TabIndex = 16;
            lblCal3.Text = "Cal3";
            // 
            // lblCal4
            // 
            lblCal4.AutoSize = true;
            lblCal4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCal4.Location = new Point(509, 184);
            lblCal4.Name = "lblCal4";
            lblCal4.Size = new Size(47, 25);
            lblCal4.TabIndex = 17;
            lblCal4.Text = "Cal4";
            // 
            // lblExamen
            // 
            lblExamen.AutoSize = true;
            lblExamen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExamen.Location = new Point(706, 184);
            lblExamen.Name = "lblExamen";
            lblExamen.Size = new Size(76, 25);
            lblExamen.TabIndex = 19;
            lblExamen.Text = "Examen";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.LimeGreen;
            btnAgregar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(53, 226);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(141, 43);
            btnAgregar.TabIndex = 20;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(780, 225);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(145, 42);
            btnEliminar.TabIndex = 21;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.DarkKhaki;
            btnExportar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(562, 230);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(153, 39);
            btnExportar.TabIndex = 22;
            btnExportar.Text = "Exportar CSV";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.CornflowerBlue;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(228, 226);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(121, 43);
            btnActualizar.TabIndex = 23;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.BackColor = Color.Orange;
            btnMostrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMostrar.ForeColor = Color.White;
            btnMostrar.Location = new Point(390, 230);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(112, 37);
            btnMostrar.TabIndex = 24;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = false;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(873, 528);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(112, 44);
            btnSalir.TabIndex = 25;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = SystemColors.Control;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.Black;
            dataGridView1.Location = new Point(12, 273);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(973, 239);
            dataGridView1.TabIndex = 26;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 584);
            Controls.Add(dataGridView1);
            Controls.Add(btnSalir);
            Controls.Add(btnMostrar);
            Controls.Add(btnActualizar);
            Controls.Add(btnExportar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(lblExamen);
            Controls.Add(lblCal4);
            Controls.Add(lblCal3);
            Controls.Add(lblCal2);
            Controls.Add(lblCal1);
            Controls.Add(lblMateria);
            Controls.Add(lblMatricula);
            Controls.Add(lblNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCal2);
            Controls.Add(txtMatricula);
            Controls.Add(txtCal4);
            Controls.Add(txtCal1);
            Controls.Add(txtMateria);
            Controls.Add(txtExamen);
            Controls.Add(txtCal3);
            Controls.Add(txtNombre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtCal3;
        private TextBox txtExamen;
        private TextBox txtMateria;
        private TextBox txtCal1;
        private TextBox txtCal4;
        private TextBox txtMatricula;
        private TextBox txtCal2;
        private Label label1;
        private Label label2;
        private Label lblNombre;
        private Label lblMatricula;
        private Label lblMateria;
        private Label lblCal1;
        private Label lblCal2;
        private Label lblCal3;
        private Label lblCal4;
        private Label lblExamen;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnExportar;
        private Button btnActualizar;
        private Button btnMostrar;
        private Button btnSalir;
        private DataGridView dataGridView1;
    }
}
