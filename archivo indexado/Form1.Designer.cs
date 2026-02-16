namespace archivo_indexado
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
            btnGuardar = new Button();
            btnBuscar = new Button();
            btnmodificar = new Button();
            btnEliminar = new Button();
            dataGridView1 = new DataGridView();
            txtnombre = new TextBox();
            txtClave = new TextBox();
            btnseleccionararchivo = new Button();
            btnGuardarcomo = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 283);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(108, 283);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnmodificar
            // 
            btnmodificar.Location = new Point(216, 283);
            btnmodificar.Name = "btnmodificar";
            btnmodificar.Size = new Size(75, 23);
            btnmodificar.TabIndex = 2;
            btnmodificar.Text = "Modificar";
            btnmodificar.UseVisualStyleBackColor = true;
            btnmodificar.Click += btnmodificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(308, 283);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(51, 33);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(332, 150);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(438, 118);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(100, 23);
            txtnombre.TabIndex = 5;
            txtnombre.TextChanged += txtnombre_TextChanged;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(438, 77);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(100, 23);
            txtClave.TabIndex = 6;
            txtClave.TextChanged += txtClave_TextChanged;
            // 
            // btnseleccionararchivo
            // 
            btnseleccionararchivo.Location = new Point(422, 283);
            btnseleccionararchivo.Name = "btnseleccionararchivo";
            btnseleccionararchivo.Size = new Size(116, 23);
            btnseleccionararchivo.TabIndex = 7;
            btnseleccionararchivo.Text = "seleccionar archivo";
            btnseleccionararchivo.UseVisualStyleBackColor = true;
            btnseleccionararchivo.Click += btnseleccionararchivo_Click;
            // 
            // btnGuardarcomo
            // 
            btnGuardarcomo.Location = new Point(557, 283);
            btnGuardarcomo.Name = "btnGuardarcomo";
            btnGuardarcomo.Size = new Size(99, 23);
            btnGuardarcomo.TabIndex = 8;
            btnGuardarcomo.Text = "Guardar como";
            btnGuardarcomo.UseVisualStyleBackColor = true;
            btnGuardarcomo.Click += btnGuardarcomo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuardarcomo);
            Controls.Add(btnseleccionararchivo);
            Controls.Add(txtClave);
            Controls.Add(txtnombre);
            Controls.Add(dataGridView1);
            Controls.Add(btnEliminar);
            Controls.Add(btnmodificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnGuardar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnBuscar;
        private Button btnmodificar;
        private Button btnEliminar;
        private DataGridView dataGridView1;
        private TextBox txtnombre;
        private TextBox txtClave;
        private Button btnseleccionararchivo;
        private Button btnGuardarcomo;
    }
}
