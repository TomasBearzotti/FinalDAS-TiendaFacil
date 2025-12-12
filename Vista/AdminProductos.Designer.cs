namespace Vista
{
    partial class AdminProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminProductos));
            dgvCatProd = new DataGridView();
            lblAcciones = new Label();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnVolver = new Button();
            lblBuscar = new Label();
            tbBuscar = new TextBox();
            gbAcciones = new GroupBox();
            btnVolverCat = new Button();
            btnEntrarCat = new Button();
            tbNombre = new TextBox();
            tbDescripcion = new TextBox();
            tbPrecio = new TextBox();
            lblNombre = new Label();
            lblDescripcion = new Label();
            lblPrecio = new Label();
            lblProveedor = new Label();
            lblAgrMod = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            gbCompletar = new GroupBox();
            cbProveedor = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvCatProd).BeginInit();
            gbAcciones.SuspendLayout();
            gbCompletar.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCatProd
            // 
            dgvCatProd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatProd.Location = new Point(19, 25);
            dgvCatProd.Name = "dgvCatProd";
            dgvCatProd.Size = new Size(586, 327);
            dgvCatProd.TabIndex = 0;
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Font = new Font("Segoe UI", 13F);
            lblAcciones.Location = new Point(311, 0);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(171, 25);
            lblAcciones.TabIndex = 1;
            lblAcciones.Text = "Acciones Categorias";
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
            btnVolver.Location = new Point(641, 40);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(111, 40);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(379, 32);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(51, 15);
            lblBuscar.TabIndex = 8;
            lblBuscar.Text = "Nombre";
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
            gbAcciones.Controls.Add(btnVolverCat);
            gbAcciones.Controls.Add(btnEntrarCat);
            gbAcciones.Controls.Add(lblBuscar);
            gbAcciones.Controls.Add(tbBuscar);
            gbAcciones.Controls.Add(btnVolver);
            gbAcciones.Controls.Add(btnBuscar);
            gbAcciones.Controls.Add(btnAgregar);
            gbAcciones.Controls.Add(btnModificar);
            gbAcciones.Controls.Add(btnEliminar);
            gbAcciones.Controls.Add(lblAcciones);
            gbAcciones.Location = new Point(29, 371);
            gbAcciones.Name = "gbAcciones";
            gbAcciones.Size = new Size(761, 94);
            gbAcciones.TabIndex = 9;
            gbAcciones.TabStop = false;
            // 
            // btnVolverCat
            // 
            btnVolverCat.Location = new Point(553, 40);
            btnVolverCat.Name = "btnVolverCat";
            btnVolverCat.Size = new Size(82, 40);
            btnVolverCat.TabIndex = 10;
            btnVolverCat.Text = "Volver a Categorias";
            btnVolverCat.UseVisualStyleBackColor = true;
            btnVolverCat.Click += btnVolverCat_Click;
            // 
            // btnEntrarCat
            // 
            btnEntrarCat.Location = new Point(465, 40);
            btnEntrarCat.Name = "btnEntrarCat";
            btnEntrarCat.Size = new Size(82, 40);
            btnEntrarCat.TabIndex = 9;
            btnEntrarCat.Text = "Entrar a Categoria";
            btnEntrarCat.UseVisualStyleBackColor = true;
            btnEntrarCat.Click += btnEntrarCat_Click;
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(78, 33);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(100, 23);
            tbNombre.TabIndex = 10;
            // 
            // tbDescripcion
            // 
            tbDescripcion.Location = new Point(78, 62);
            tbDescripcion.Name = "tbDescripcion";
            tbDescripcion.Size = new Size(100, 23);
            tbDescripcion.TabIndex = 11;
            // 
            // tbPrecio
            // 
            tbPrecio.Location = new Point(78, 120);
            tbPrecio.Name = "tbPrecio";
            tbPrecio.Size = new Size(100, 23);
            tbPrecio.TabIndex = 12;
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
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(3, 65);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 15;
            lblDescripcion.Text = "Descripcion";
            lblDescripcion.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(20, 123);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 16;
            lblPrecio.Text = "Precio";
            lblPrecio.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(9, 94);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(61, 15);
            lblProveedor.TabIndex = 17;
            lblProveedor.Text = "Proveedor";
            lblProveedor.TextAlign = ContentAlignment.TopCenter;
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
            gbCompletar.Controls.Add(cbProveedor);
            gbCompletar.Controls.Add(btnGuardar);
            gbCompletar.Controls.Add(btnCancelar);
            gbCompletar.Controls.Add(lblAgrMod);
            gbCompletar.Controls.Add(lblProveedor);
            gbCompletar.Controls.Add(lblPrecio);
            gbCompletar.Controls.Add(lblDescripcion);
            gbCompletar.Controls.Add(lblNombre);
            gbCompletar.Controls.Add(tbPrecio);
            gbCompletar.Controls.Add(tbDescripcion);
            gbCompletar.Controls.Add(tbNombre);
            gbCompletar.Location = new Point(621, 99);
            gbCompletar.Name = "gbCompletar";
            gbCompletar.Size = new Size(186, 206);
            gbCompletar.TabIndex = 21;
            gbCompletar.TabStop = false;
            // 
            // cbProveedor
            // 
            cbProveedor.FormattingEnabled = true;
            cbProveedor.Location = new Point(78, 91);
            cbProveedor.Name = "cbProveedor";
            cbProveedor.Size = new Size(100, 23);
            cbProveedor.TabIndex = 22;
            // 
            // AdminProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(819, 477);
            Controls.Add(gbCompletar);
            Controls.Add(gbAcciones);
            Controls.Add(dgvCatProd);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AdminProductos";
            Text = "Tienda Facil: Administacion de Categorias y Productos";
            ((System.ComponentModel.ISupportInitialize)dgvCatProd).EndInit();
            gbAcciones.ResumeLayout(false);
            gbAcciones.PerformLayout();
            gbCompletar.ResumeLayout(false);
            gbCompletar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCatProd;
        private Label lblAcciones;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnVolver;
        private Label lblBuscar;
        private TextBox tbBuscar;
        private GroupBox gbAcciones;
        private TextBox tbNombre;
        private TextBox tbDescripcion;
        private TextBox tbPrecio;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblPrecio;
        private Label lblProveedor;
        private Label lblAgrMod;
        private Button btnCancelar;
        private Button btnGuardar;
        private GroupBox gbCompletar;
        private Button btnVolverCat;
        private Button btnEntrarCat;
        private ComboBox cbProveedor;
    }
}