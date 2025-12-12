namespace Vista
{
    partial class GestionarVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionarVentas));
            dgvCatProd = new DataGridView();
            lblAcciones = new Label();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnAgregar = new Button();
            btnBuscarCat = new Button();
            btnVolver = new Button();
            lblCatBuscar = new Label();
            tbBuscarCat = new TextBox();
            gbAccionesCat = new GroupBox();
            btnEntrarCat = new Button();
            btnVolverCat = new Button();
            lblAgrMod = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            gbCompletar = new GroupBox();
            dtpFechaFac = new DateTimePicker();
            lblFecha = new Label();
            cbCliente = new ComboBox();
            lbProductos = new ListBox();
            lblCliente = new Label();
            gbAccionesProd = new GroupBox();
            lblCantProduc = new Label();
            tbCantProdu = new TextBox();
            lblProduc = new Label();
            lblAccionesProd = new Label();
            tbBuscarProd = new TextBox();
            btnBuscarProd = new Button();
            btnCrearVenta = new Button();
            btnModificarVenta = new Button();
            btnEliminarVenta = new Button();
            lblAccionesVenta = new Label();
            gbAccionesVentas = new GroupBox();
            btnVolverListado = new Button();
            btnAbrirFactura = new Button();
            dgvFacturas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCatProd).BeginInit();
            gbAccionesCat.SuspendLayout();
            gbCompletar.SuspendLayout();
            gbAccionesProd.SuspendLayout();
            gbAccionesVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            SuspendLayout();
            // 
            // dgvCatProd
            // 
            dgvCatProd.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatProd.Location = new Point(12, 226);
            dgvCatProd.Name = "dgvCatProd";
            dgvCatProd.Size = new Size(479, 286);
            dgvCatProd.TabIndex = 0;
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Font = new Font("Segoe UI", 13F);
            lblAcciones.Location = new Point(84, 0);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(171, 25);
            lblAcciones.TabIndex = 1;
            lblAcciones.Text = "Acciones Categorias";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(94, 33);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(82, 40);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(6, 79);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(82, 40);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(6, 33);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(82, 40);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscarCat
            // 
            btnBuscarCat.Location = new Point(95, 43);
            btnBuscarCat.Name = "btnBuscarCat";
            btnBuscarCat.Size = new Size(82, 40);
            btnBuscarCat.TabIndex = 5;
            btnBuscarCat.Text = "Buscar";
            btnBuscarCat.UseVisualStyleBackColor = true;
            btnBuscarCat.Click += btnBuscarCat_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(185, 79);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(111, 40);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblCatBuscar
            // 
            lblCatBuscar.AutoSize = true;
            lblCatBuscar.Location = new Point(183, 56);
            lblCatBuscar.Name = "lblCatBuscar";
            lblCatBuscar.Size = new Size(58, 15);
            lblCatBuscar.TabIndex = 8;
            lblCatBuscar.Text = "Categoria";
            // 
            // tbBuscarCat
            // 
            tbBuscarCat.Location = new Point(247, 53);
            tbBuscarCat.Name = "tbBuscarCat";
            tbBuscarCat.Size = new Size(77, 23);
            tbBuscarCat.TabIndex = 7;
            // 
            // gbAccionesCat
            // 
            gbAccionesCat.Controls.Add(btnEntrarCat);
            gbAccionesCat.Controls.Add(lblCatBuscar);
            gbAccionesCat.Controls.Add(tbBuscarCat);
            gbAccionesCat.Controls.Add(btnBuscarCat);
            gbAccionesCat.Controls.Add(lblAcciones);
            gbAccionesCat.Location = new Point(513, 411);
            gbAccionesCat.Name = "gbAccionesCat";
            gbAccionesCat.Size = new Size(333, 101);
            gbAccionesCat.TabIndex = 9;
            gbAccionesCat.TabStop = false;
            // 
            // btnEntrarCat
            // 
            btnEntrarCat.Location = new Point(6, 43);
            btnEntrarCat.Name = "btnEntrarCat";
            btnEntrarCat.Size = new Size(82, 40);
            btnEntrarCat.TabIndex = 9;
            btnEntrarCat.Text = "Entrar a Categoria";
            btnEntrarCat.UseVisualStyleBackColor = true;
            btnEntrarCat.Click += btnEntrarCat_Click;
            // 
            // btnVolverCat
            // 
            btnVolverCat.Location = new Point(413, 56);
            btnVolverCat.Name = "btnVolverCat";
            btnVolverCat.Size = new Size(82, 40);
            btnVolverCat.TabIndex = 10;
            btnVolverCat.Text = "Volver a Categorias";
            btnVolverCat.UseVisualStyleBackColor = true;
            btnVolverCat.Click += btnVolverCat_Click;
            // 
            // lblAgrMod
            // 
            lblAgrMod.AutoSize = true;
            lblAgrMod.Font = new Font("Segoe UI", 11F);
            lblAgrMod.Location = new Point(125, 0);
            lblAgrMod.Name = "lblAgrMod";
            lblAgrMod.Size = new Size(73, 20);
            lblAgrMod.TabIndex = 18;
            lblAgrMod.Text = "Modificar";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(6, 349);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(242, 349);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // gbCompletar
            // 
            gbCompletar.Controls.Add(dtpFechaFac);
            gbCompletar.Controls.Add(lblFecha);
            gbCompletar.Controls.Add(cbCliente);
            gbCompletar.Controls.Add(lbProductos);
            gbCompletar.Controls.Add(lblCliente);
            gbCompletar.Controls.Add(btnGuardar);
            gbCompletar.Controls.Add(btnCancelar);
            gbCompletar.Controls.Add(lblAgrMod);
            gbCompletar.Location = new Point(523, 12);
            gbCompletar.Name = "gbCompletar";
            gbCompletar.Size = new Size(323, 378);
            gbCompletar.TabIndex = 21;
            gbCompletar.TabStop = false;
            // 
            // dtpFechaFac
            // 
            dtpFechaFac.Format = DateTimePickerFormat.Short;
            dtpFechaFac.Location = new Point(132, 30);
            dtpFechaFac.Name = "dtpFechaFac";
            dtpFechaFac.Size = new Size(102, 23);
            dtpFechaFac.TabIndex = 26;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(68, 36);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(38, 15);
            lblFecha.TabIndex = 25;
            lblFecha.Text = "Fecha";
            // 
            // cbCliente
            // 
            cbCliente.FormattingEnabled = true;
            cbCliente.Location = new Point(132, 64);
            cbCliente.Name = "cbCliente";
            cbCliente.Size = new Size(102, 23);
            cbCliente.TabIndex = 24;
            // 
            // lbProductos
            // 
            lbProductos.FormattingEnabled = true;
            lbProductos.ItemHeight = 15;
            lbProductos.Location = new Point(6, 95);
            lbProductos.Name = "lbProductos";
            lbProductos.Size = new Size(308, 229);
            lbProductos.TabIndex = 23;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(68, 67);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(44, 15);
            lblCliente.TabIndex = 21;
            lblCliente.Text = "Cliente";
            // 
            // gbAccionesProd
            // 
            gbAccionesProd.Controls.Add(lblCantProduc);
            gbAccionesProd.Controls.Add(tbCantProdu);
            gbAccionesProd.Controls.Add(lblProduc);
            gbAccionesProd.Controls.Add(lblAccionesProd);
            gbAccionesProd.Controls.Add(tbBuscarProd);
            gbAccionesProd.Controls.Add(btnVolverCat);
            gbAccionesProd.Controls.Add(btnModificar);
            gbAccionesProd.Controls.Add(btnBuscarProd);
            gbAccionesProd.Controls.Add(btnAgregar);
            gbAccionesProd.Controls.Add(btnEliminar);
            gbAccionesProd.Location = new Point(338, 526);
            gbAccionesProd.Name = "gbAccionesProd";
            gbAccionesProd.Size = new Size(508, 133);
            gbAccionesProd.TabIndex = 22;
            gbAccionesProd.TabStop = false;
            // 
            // lblCantProduc
            // 
            lblCantProduc.Location = new Point(182, 40);
            lblCantProduc.Name = "lblCantProduc";
            lblCantProduc.Size = new Size(112, 30);
            lblCantProduc.TabIndex = 25;
            lblCantProduc.Text = "Cantidad del Producto Vendido";
            // 
            // tbCantProdu
            // 
            tbCantProdu.Location = new Point(300, 43);
            tbCantProdu.Name = "tbCantProdu";
            tbCantProdu.Size = new Size(83, 23);
            tbCantProdu.TabIndex = 24;
            // 
            // lblProduc
            // 
            lblProduc.AutoSize = true;
            lblProduc.Location = new Point(201, 92);
            lblProduc.Name = "lblProduc";
            lblProduc.Size = new Size(56, 15);
            lblProduc.TabIndex = 23;
            lblProduc.Text = "Producto";
            // 
            // lblAccionesProd
            // 
            lblAccionesProd.AutoSize = true;
            lblAccionesProd.Font = new Font("Segoe UI", 13F);
            lblAccionesProd.Location = new Point(139, 0);
            lblAccionesProd.Name = "lblAccionesProd";
            lblAccionesProd.Size = new Size(221, 25);
            lblAccionesProd.TabIndex = 23;
            lblAccionesProd.Text = "Acciones Producto Factura";
            // 
            // tbBuscarProd
            // 
            tbBuscarProd.Location = new Point(300, 87);
            tbBuscarProd.Name = "tbBuscarProd";
            tbBuscarProd.Size = new Size(83, 23);
            tbBuscarProd.TabIndex = 10;
            // 
            // btnBuscarProd
            // 
            btnBuscarProd.Location = new Point(94, 79);
            btnBuscarProd.Name = "btnBuscarProd";
            btnBuscarProd.Size = new Size(82, 40);
            btnBuscarProd.TabIndex = 23;
            btnBuscarProd.Text = "Buscar";
            btnBuscarProd.UseVisualStyleBackColor = true;
            btnBuscarProd.Click += btnBuscarProd_Click;
            // 
            // btnCrearVenta
            // 
            btnCrearVenta.Location = new Point(9, 36);
            btnCrearVenta.Name = "btnCrearVenta";
            btnCrearVenta.Size = new Size(82, 40);
            btnCrearVenta.TabIndex = 24;
            btnCrearVenta.Text = "Crear";
            btnCrearVenta.UseVisualStyleBackColor = true;
            btnCrearVenta.Click += btnCrearVenta_Click;
            // 
            // btnModificarVenta
            // 
            btnModificarVenta.Location = new Point(97, 36);
            btnModificarVenta.Name = "btnModificarVenta";
            btnModificarVenta.Size = new Size(82, 40);
            btnModificarVenta.TabIndex = 25;
            btnModificarVenta.Text = "Modificar";
            btnModificarVenta.UseVisualStyleBackColor = true;
            btnModificarVenta.Click += btnModificarVenta_Click;
            // 
            // btnEliminarVenta
            // 
            btnEliminarVenta.Location = new Point(185, 36);
            btnEliminarVenta.Name = "btnEliminarVenta";
            btnEliminarVenta.Size = new Size(82, 40);
            btnEliminarVenta.TabIndex = 26;
            btnEliminarVenta.Text = "Eliminar";
            btnEliminarVenta.UseVisualStyleBackColor = true;
            btnEliminarVenta.Click += btnEliminarVenta_Click;
            // 
            // lblAccionesVenta
            // 
            lblAccionesVenta.AutoSize = true;
            lblAccionesVenta.Font = new Font("Segoe UI", 13F);
            lblAccionesVenta.Location = new Point(68, -2);
            lblAccionesVenta.Name = "lblAccionesVenta";
            lblAccionesVenta.Size = new Size(139, 25);
            lblAccionesVenta.TabIndex = 27;
            lblAccionesVenta.Text = "Acciones Ventas";
            // 
            // gbAccionesVentas
            // 
            gbAccionesVentas.Controls.Add(btnEliminarVenta);
            gbAccionesVentas.Controls.Add(btnVolverListado);
            gbAccionesVentas.Controls.Add(btnAbrirFactura);
            gbAccionesVentas.Controls.Add(lblAccionesVenta);
            gbAccionesVentas.Controls.Add(btnModificarVenta);
            gbAccionesVentas.Controls.Add(btnCrearVenta);
            gbAccionesVentas.Controls.Add(btnVolver);
            gbAccionesVentas.Location = new Point(12, 526);
            gbAccionesVentas.Name = "gbAccionesVentas";
            gbAccionesVentas.Size = new Size(308, 133);
            gbAccionesVentas.TabIndex = 28;
            gbAccionesVentas.TabStop = false;
            // 
            // btnVolverListado
            // 
            btnVolverListado.Location = new Point(97, 79);
            btnVolverListado.Name = "btnVolverListado";
            btnVolverListado.Size = new Size(82, 40);
            btnVolverListado.TabIndex = 29;
            btnVolverListado.Text = "Volver a Listado";
            btnVolverListado.UseVisualStyleBackColor = true;
            btnVolverListado.Click += btnVolverListado_Click;
            // 
            // btnAbrirFactura
            // 
            btnAbrirFactura.Location = new Point(9, 79);
            btnAbrirFactura.Name = "btnAbrirFactura";
            btnAbrirFactura.Size = new Size(82, 40);
            btnAbrirFactura.TabIndex = 28;
            btnAbrirFactura.Text = "Abrir Factura";
            btnAbrirFactura.UseVisualStyleBackColor = true;
            btnAbrirFactura.Click += btnAbrirFactura_Click;
            // 
            // dgvFacturas
            // 
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Location = new Point(12, 12);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.Size = new Size(479, 186);
            dgvFacturas.TabIndex = 30;
            // 
            // GestionarVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(869, 667);
            Controls.Add(dgvFacturas);
            Controls.Add(gbAccionesVentas);
            Controls.Add(gbAccionesProd);
            Controls.Add(gbCompletar);
            Controls.Add(gbAccionesCat);
            Controls.Add(dgvCatProd);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "GestionarVentas";
            Text = "Tienda Facil: Gestion de Ventas";
            ((System.ComponentModel.ISupportInitialize)dgvCatProd).EndInit();
            gbAccionesCat.ResumeLayout(false);
            gbAccionesCat.PerformLayout();
            gbCompletar.ResumeLayout(false);
            gbCompletar.PerformLayout();
            gbAccionesProd.ResumeLayout(false);
            gbAccionesProd.PerformLayout();
            gbAccionesVentas.ResumeLayout(false);
            gbAccionesVentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCatProd;
        private Label lblAcciones;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAgregar;
        private Button btnBuscarCat;
        private Button btnVolver;
        private Label lblCatBuscar;
        private TextBox tbBuscarCat;
        private GroupBox gbAccionesCat;
        private Label lblAgrMod;
        private Button btnCancelar;
        private Button btnGuardar;
        private GroupBox gbCompletar;
        private Button btnVolverCat;
        private Button btnEntrarCat;
        private GroupBox gbAccionesProd;
        private TextBox tbBuscarProd;
        private Button btnBuscarProd;
        private Label lblProduc;
        private Label lblAccionesProd;
        private Label lblCliente;
        private Button btnCrearVenta;
        private Button btnModificarVenta;
        private Button btnEliminarVenta;
        private Label lblAccionesVenta;
        private GroupBox gbAccionesVentas;
        private TextBox tbCantProdu;
        private Label lblCantProduc;
        private Button btnAbrirFactura;
        private Button btnVolverListado;
        private ListBox lbProductos;
        private DateTimePicker dtpFechaFac;
        private Label lblFecha;
        private ComboBox cbCliente;
        private DataGridView dgvFacturas;
    }
}