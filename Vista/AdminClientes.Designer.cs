namespace Vista
{
    partial class AdminClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminClientes));
            dgvClientes = new DataGridView();
            lblAcciones = new Label();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnVolver = new Button();
            lblDNIoCuitBuscar = new Label();
            tbBuscar = new TextBox();
            gbAcciones = new GroupBox();
            tbNombre = new TextBox();
            tbDNICUIT = new TextBox();
            tbDireccion = new TextBox();
            tbContacto = new TextBox();
            lblNombre = new Label();
            lblDnioCuitAgregar = new Label();
            lblDireccion = new Label();
            lblContacto = new Label();
            lblAgrMod = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            gbCompletar = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            gbAcciones.SuspendLayout();
            gbCompletar.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(19, 25);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(586, 327);
            dgvClientes.TabIndex = 0;
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Font = new Font("Segoe UI", 13F);
            lblAcciones.Location = new Point(250, 0);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(82, 25);
            lblAcciones.TabIndex = 1;
            lblAcciones.Text = "Acciones";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(183, 40);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(82, 40);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(95, 40);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(82, 40);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(7, 40);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(82, 40);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(271, 40);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(82, 40);
            btnBuscar.TabIndex = 5;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(465, 40);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(111, 40);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblDNIoCuitBuscar
            // 
            lblDNIoCuitBuscar.AutoSize = true;
            lblDNIoCuitBuscar.Location = new Point(374, 32);
            lblDNIoCuitBuscar.Name = "lblDNIoCuitBuscar";
            lblDNIoCuitBuscar.Size = new Size(63, 15);
            lblDNIoCuitBuscar.TabIndex = 8;
            lblDNIoCuitBuscar.Text = "DNI / CUIT";
            // 
            // tbBuscar
            // 
            tbBuscar.Location = new Point(359, 50);
            tbBuscar.Name = "tbBuscar";
            tbBuscar.Size = new Size(100, 23);
            tbBuscar.TabIndex = 7;
            // 
            // gbAcciones
            // 
            gbAcciones.Controls.Add(lblDNIoCuitBuscar);
            gbAcciones.Controls.Add(tbBuscar);
            gbAcciones.Controls.Add(btnVolver);
            gbAcciones.Controls.Add(btnBuscar);
            gbAcciones.Controls.Add(btnAgregar);
            gbAcciones.Controls.Add(btnModificar);
            gbAcciones.Controls.Add(btnEliminar);
            gbAcciones.Controls.Add(lblAcciones);
            gbAcciones.Location = new Point(19, 370);
            gbAcciones.Name = "gbAcciones";
            gbAcciones.Size = new Size(586, 94);
            gbAcciones.TabIndex = 9;
            gbAcciones.TabStop = false;
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(78, 33);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(100, 23);
            tbNombre.TabIndex = 10;
            // 
            // tbDNICUIT
            // 
            tbDNICUIT.Location = new Point(78, 62);
            tbDNICUIT.Name = "tbDNICUIT";
            tbDNICUIT.Size = new Size(100, 23);
            tbDNICUIT.TabIndex = 11;
            // 
            // tbDireccion
            // 
            tbDireccion.Location = new Point(78, 91);
            tbDireccion.Name = "tbDireccion";
            tbDireccion.Size = new Size(100, 23);
            tbDireccion.TabIndex = 12;
            // 
            // tbContacto
            // 
            tbContacto.Location = new Point(78, 120);
            tbContacto.Name = "tbContacto";
            tbContacto.Size = new Size(100, 23);
            tbContacto.TabIndex = 13;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(9, 36);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 14;
            lblNombre.Text = "Nombre";
            // 
            // lblDnioCuitAgregar
            // 
            lblDnioCuitAgregar.AutoSize = true;
            lblDnioCuitAgregar.Location = new Point(9, 65);
            lblDnioCuitAgregar.Name = "lblDnioCuitAgregar";
            lblDnioCuitAgregar.Size = new Size(63, 15);
            lblDnioCuitAgregar.TabIndex = 15;
            lblDnioCuitAgregar.Text = "DNI / CUIT";
            lblDnioCuitAgregar.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(9, 94);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 16;
            lblDireccion.Text = "Direccion";
            lblDireccion.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Location = new Point(9, 123);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(56, 15);
            lblContacto.TabIndex = 17;
            lblContacto.Text = "Contacto";
            lblContacto.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblAgrMod
            // 
            lblAgrMod.AutoSize = true;
            lblAgrMod.Font = new Font("Segoe UI", 11F);
            lblAgrMod.Location = new Point(56, 0);
            lblAgrMod.Name = "lblAgrMod";
            lblAgrMod.Size = new Size(73, 20);
            lblAgrMod.TabIndex = 18;
            lblAgrMod.Text = "Modificar";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(9, 166);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(103, 166);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // gbCompletar
            // 
            gbCompletar.Controls.Add(btnGuardar);
            gbCompletar.Controls.Add(btnCancelar);
            gbCompletar.Controls.Add(lblAgrMod);
            gbCompletar.Controls.Add(lblContacto);
            gbCompletar.Controls.Add(lblDireccion);
            gbCompletar.Controls.Add(lblDnioCuitAgregar);
            gbCompletar.Controls.Add(lblNombre);
            gbCompletar.Controls.Add(tbContacto);
            gbCompletar.Controls.Add(tbDireccion);
            gbCompletar.Controls.Add(tbDNICUIT);
            gbCompletar.Controls.Add(tbNombre);
            gbCompletar.Location = new Point(621, 99);
            gbCompletar.Name = "gbCompletar";
            gbCompletar.Size = new Size(186, 206);
            gbCompletar.TabIndex = 21;
            gbCompletar.TabStop = false;
            // 
            // AdminClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(819, 477);
            Controls.Add(gbCompletar);
            Controls.Add(gbAcciones);
            Controls.Add(dgvClientes);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AdminClientes";
            Text = "Tienda Facil: Administacion de Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            gbAcciones.ResumeLayout(false);
            gbAcciones.PerformLayout();
            gbCompletar.ResumeLayout(false);
            gbCompletar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvClientes;
        private Label lblAcciones;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnVolver;
        private Label lblDNIoCuitBuscar;
        private TextBox tbBuscar;
        private GroupBox gbAcciones;
        private TextBox tbNombre;
        private TextBox tbDNICUIT;
        private TextBox tbDireccion;
        private TextBox tbContacto;
        private Label lblNombre;
        private Label lblDnioCuitAgregar;
        private Label lblDireccion;
        private Label lblContacto;
        private Label lblAgrMod;
        private Button btnCancelar;
        private Button btnGuardar;
        private GroupBox gbCompletar;
    }
}