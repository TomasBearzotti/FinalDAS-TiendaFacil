namespace Vista
{
    partial class ReporteVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReporteVentas));
            btnVolver = new Button();
            btnIrVentas = new Button();
            btnIrStock = new Button();
            lblMasAcciones = new Label();
            gbMasAcciones = new GroupBox();
            dgvFacturas = new DataGridView();
            dgvVentaCliente = new DataGridView();
            dgvProductosVendidos = new DataGridView();
            lblListadoFac = new Label();
            lblTotalVendidoCliente = new Label();
            lblProductosVendidos = new Label();
            lblRangoProductos = new Label();
            lblRangoFacturas = new Label();
            lblRangoClientes = new Label();
            dtpHastaFacturas = new DateTimePicker();
            dtpDesdeFacturas = new DateTimePicker();
            lblDesdeFacturas = new Label();
            lblHastaFacturas = new Label();
            lblHastaClientes = new Label();
            lblDesdeClientes = new Label();
            dtpDesdeClientes = new DateTimePicker();
            dtpHastaClientes = new DateTimePicker();
            lblHastaProductos = new Label();
            lblDesdeProductos = new Label();
            dtpDesdeProductos = new DateTimePicker();
            dtpHastaProductos = new DateTimePicker();
            btnAbrir = new Button();
            btnVolverListado = new Button();
            lblFacturaCliente = new Label();
            tbBuscarFacturaCliente = new TextBox();
            btnBuscarFactura = new Button();
            lblBuscarCliente = new Label();
            tbBuscarCliente = new TextBox();
            btnBusarCliente = new Button();
            lblBuscarProducto = new Label();
            textBox1 = new TextBox();
            btnBuscarProducto = new Button();
            gbProductos = new GroupBox();
            gbClientes = new GroupBox();
            gbFacturas = new GroupBox();
            gbMasAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVentaCliente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductosVendidos).BeginInit();
            gbProductos.SuspendLayout();
            gbClientes.SuspendLayout();
            gbFacturas.SuspendLayout();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(182, 36);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(111, 40);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver al Menu Principal";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnIrVentas
            // 
            btnIrVentas.Location = new Point(6, 36);
            btnIrVentas.Name = "btnIrVentas";
            btnIrVentas.Size = new Size(82, 40);
            btnIrVentas.TabIndex = 24;
            btnIrVentas.Text = "Ir a Ventas";
            btnIrVentas.UseVisualStyleBackColor = true;
            btnIrVentas.Click += btnIrVentas_Click;
            // 
            // btnIrStock
            // 
            btnIrStock.Location = new Point(94, 36);
            btnIrStock.Name = "btnIrStock";
            btnIrStock.Size = new Size(82, 40);
            btnIrStock.TabIndex = 25;
            btnIrStock.Text = "Ir a Stock";
            btnIrStock.UseVisualStyleBackColor = true;
            btnIrStock.Click += btnIrStock_Click;
            // 
            // lblMasAcciones
            // 
            lblMasAcciones.AutoSize = true;
            lblMasAcciones.Font = new Font("Segoe UI", 13F);
            lblMasAcciones.Location = new Point(84, 0);
            lblMasAcciones.Name = "lblMasAcciones";
            lblMasAcciones.Size = new Size(120, 25);
            lblMasAcciones.TabIndex = 27;
            lblMasAcciones.Text = "Mas Acciones";
            // 
            // gbMasAcciones
            // 
            gbMasAcciones.Controls.Add(lblMasAcciones);
            gbMasAcciones.Controls.Add(btnIrStock);
            gbMasAcciones.Controls.Add(btnIrVentas);
            gbMasAcciones.Controls.Add(btnVolver);
            gbMasAcciones.Location = new Point(795, 562);
            gbMasAcciones.Name = "gbMasAcciones";
            gbMasAcciones.Size = new Size(299, 83);
            gbMasAcciones.TabIndex = 28;
            gbMasAcciones.TabStop = false;
            // 
            // dgvFacturas
            // 
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Location = new Point(12, 12);
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.Size = new Size(757, 193);
            dgvFacturas.TabIndex = 30;
            // 
            // dgvVentaCliente
            // 
            dgvVentaCliente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentaCliente.Location = new Point(12, 211);
            dgvVentaCliente.Name = "dgvVentaCliente";
            dgvVentaCliente.Size = new Size(757, 193);
            dgvVentaCliente.TabIndex = 31;
            // 
            // dgvProductosVendidos
            // 
            dgvProductosVendidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductosVendidos.Location = new Point(12, 410);
            dgvProductosVendidos.Name = "dgvProductosVendidos";
            dgvProductosVendidos.Size = new Size(757, 193);
            dgvProductosVendidos.TabIndex = 32;
            // 
            // lblListadoFac
            // 
            lblListadoFac.AutoSize = true;
            lblListadoFac.Font = new Font("Segoe UI", 13F);
            lblListadoFac.Location = new Point(84, 0);
            lblListadoFac.Name = "lblListadoFac";
            lblListadoFac.Size = new Size(163, 25);
            lblListadoFac.TabIndex = 33;
            lblListadoFac.Text = "Listado de Facturas";
            // 
            // lblTotalVendidoCliente
            // 
            lblTotalVendidoCliente.AutoSize = true;
            lblTotalVendidoCliente.Font = new Font("Segoe UI", 13F);
            lblTotalVendidoCliente.Location = new Point(57, 8);
            lblTotalVendidoCliente.Name = "lblTotalVendidoCliente";
            lblTotalVendidoCliente.Size = new Size(225, 25);
            lblTotalVendidoCliente.TabIndex = 34;
            lblTotalVendidoCliente.Text = "Totales Vendidos a Clientes";
            // 
            // lblProductosVendidos
            // 
            lblProductosVendidos.AutoSize = true;
            lblProductosVendidos.Font = new Font("Segoe UI", 13F);
            lblProductosVendidos.Location = new Point(57, 0);
            lblProductosVendidos.Name = "lblProductosVendidos";
            lblProductosVendidos.Size = new Size(210, 25);
            lblProductosVendidos.TabIndex = 35;
            lblProductosVendidos.Text = "Productos mas Vendidos";
            // 
            // lblRangoProductos
            // 
            lblRangoProductos.AutoSize = true;
            lblRangoProductos.Location = new Point(4, 40);
            lblRangoProductos.Name = "lblRangoProductos";
            lblRangoProductos.Size = new Size(96, 15);
            lblRangoProductos.TabIndex = 36;
            lblRangoProductos.Text = "Rango de Fechas";
            // 
            // lblRangoFacturas
            // 
            lblRangoFacturas.AutoSize = true;
            lblRangoFacturas.Location = new Point(2, 38);
            lblRangoFacturas.Name = "lblRangoFacturas";
            lblRangoFacturas.Size = new Size(96, 15);
            lblRangoFacturas.TabIndex = 37;
            lblRangoFacturas.Text = "Rango de Fechas";
            // 
            // lblRangoClientes
            // 
            lblRangoClientes.AutoSize = true;
            lblRangoClientes.Location = new Point(2, 53);
            lblRangoClientes.Name = "lblRangoClientes";
            lblRangoClientes.Size = new Size(96, 15);
            lblRangoClientes.TabIndex = 38;
            lblRangoClientes.Text = "Rango de Fechas";
            // 
            // dtpHastaFacturas
            // 
            dtpHastaFacturas.Format = DateTimePickerFormat.Short;
            dtpHastaFacturas.Location = new Point(217, 53);
            dtpHastaFacturas.Name = "dtpHastaFacturas";
            dtpHastaFacturas.Size = new Size(102, 23);
            dtpHastaFacturas.TabIndex = 39;
            dtpHastaFacturas.ValueChanged += dtpHastaFacturas_ValueChanged;
            // 
            // dtpDesdeFacturas
            // 
            dtpDesdeFacturas.Format = DateTimePickerFormat.Short;
            dtpDesdeFacturas.Location = new Point(104, 53);
            dtpDesdeFacturas.Name = "dtpDesdeFacturas";
            dtpDesdeFacturas.Size = new Size(102, 23);
            dtpDesdeFacturas.TabIndex = 40;
            dtpDesdeFacturas.ValueChanged += dtpDesdeFacturas_ValueChanged;
            // 
            // lblDesdeFacturas
            // 
            lblDesdeFacturas.AutoSize = true;
            lblDesdeFacturas.Location = new Point(130, 35);
            lblDesdeFacturas.Name = "lblDesdeFacturas";
            lblDesdeFacturas.Size = new Size(39, 15);
            lblDesdeFacturas.TabIndex = 41;
            lblDesdeFacturas.Text = "Desde";
            // 
            // lblHastaFacturas
            // 
            lblHastaFacturas.AutoSize = true;
            lblHastaFacturas.Location = new Point(247, 35);
            lblHastaFacturas.Name = "lblHastaFacturas";
            lblHastaFacturas.Size = new Size(37, 15);
            lblHastaFacturas.TabIndex = 42;
            lblHastaFacturas.Text = "Hasta";
            // 
            // lblHastaClientes
            // 
            lblHastaClientes.AutoSize = true;
            lblHastaClientes.Location = new Point(245, 44);
            lblHastaClientes.Name = "lblHastaClientes";
            lblHastaClientes.Size = new Size(37, 15);
            lblHastaClientes.TabIndex = 46;
            lblHastaClientes.Text = "Hasta";
            // 
            // lblDesdeClientes
            // 
            lblDesdeClientes.AutoSize = true;
            lblDesdeClientes.Location = new Point(128, 44);
            lblDesdeClientes.Name = "lblDesdeClientes";
            lblDesdeClientes.Size = new Size(39, 15);
            lblDesdeClientes.TabIndex = 45;
            lblDesdeClientes.Text = "Desde";
            // 
            // dtpDesdeClientes
            // 
            dtpDesdeClientes.Format = DateTimePickerFormat.Short;
            dtpDesdeClientes.Location = new Point(102, 62);
            dtpDesdeClientes.Name = "dtpDesdeClientes";
            dtpDesdeClientes.Size = new Size(102, 23);
            dtpDesdeClientes.TabIndex = 44;
            dtpDesdeClientes.ValueChanged += dtpDesdeClientes_ValueChanged;
            // 
            // dtpHastaClientes
            // 
            dtpHastaClientes.Format = DateTimePickerFormat.Short;
            dtpHastaClientes.Location = new Point(215, 62);
            dtpHastaClientes.Name = "dtpHastaClientes";
            dtpHastaClientes.Size = new Size(102, 23);
            dtpHastaClientes.TabIndex = 43;
            dtpHastaClientes.ValueChanged += dtpHastaClientes_ValueChanged;
            // 
            // lblHastaProductos
            // 
            lblHastaProductos.AutoSize = true;
            lblHastaProductos.Location = new Point(253, 31);
            lblHastaProductos.Name = "lblHastaProductos";
            lblHastaProductos.Size = new Size(37, 15);
            lblHastaProductos.TabIndex = 50;
            lblHastaProductos.Text = "Hasta";
            // 
            // lblDesdeProductos
            // 
            lblDesdeProductos.AutoSize = true;
            lblDesdeProductos.Location = new Point(136, 31);
            lblDesdeProductos.Name = "lblDesdeProductos";
            lblDesdeProductos.Size = new Size(39, 15);
            lblDesdeProductos.TabIndex = 49;
            lblDesdeProductos.Text = "Desde";
            // 
            // dtpDesdeProductos
            // 
            dtpDesdeProductos.Format = DateTimePickerFormat.Short;
            dtpDesdeProductos.Location = new Point(110, 49);
            dtpDesdeProductos.Name = "dtpDesdeProductos";
            dtpDesdeProductos.Size = new Size(102, 23);
            dtpDesdeProductos.TabIndex = 48;
            dtpDesdeProductos.ValueChanged += dtpDesdeProductos_ValueChanged;
            // 
            // dtpHastaProductos
            // 
            dtpHastaProductos.Format = DateTimePickerFormat.Short;
            dtpHastaProductos.Location = new Point(223, 49);
            dtpHastaProductos.Name = "dtpHastaProductos";
            dtpHastaProductos.Size = new Size(102, 23);
            dtpHastaProductos.TabIndex = 47;
            dtpHastaProductos.ValueChanged += dtpHastaProductos_ValueChanged;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(8, 121);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(82, 40);
            btnAbrir.TabIndex = 51;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnVolverListado
            // 
            btnVolverListado.Location = new Point(98, 121);
            btnVolverListado.Name = "btnVolverListado";
            btnVolverListado.Size = new Size(82, 40);
            btnVolverListado.TabIndex = 52;
            btnVolverListado.Text = "Volver a Listado";
            btnVolverListado.UseVisualStyleBackColor = true;
            btnVolverListado.Click += btnVolverListado_Click;
            // 
            // lblFacturaCliente
            // 
            lblFacturaCliente.AutoSize = true;
            lblFacturaCliente.Location = new Point(136, 88);
            lblFacturaCliente.Name = "lblFacturaCliente";
            lblFacturaCliente.Size = new Size(44, 15);
            lblFacturaCliente.TabIndex = 56;
            lblFacturaCliente.Text = "Cliente";
            // 
            // tbBuscarFacturaCliente
            // 
            tbBuscarFacturaCliente.Location = new Point(207, 85);
            tbBuscarFacturaCliente.Name = "tbBuscarFacturaCliente";
            tbBuscarFacturaCliente.Size = new Size(83, 23);
            tbBuscarFacturaCliente.TabIndex = 55;
            // 
            // btnBuscarFactura
            // 
            btnBuscarFactura.Location = new Point(8, 75);
            btnBuscarFactura.Name = "btnBuscarFactura";
            btnBuscarFactura.Size = new Size(82, 40);
            btnBuscarFactura.TabIndex = 57;
            btnBuscarFactura.Text = "Buscar Factura";
            btnBuscarFactura.UseVisualStyleBackColor = true;
            btnBuscarFactura.Click += btnBuscarFactura_Click;
            // 
            // lblBuscarCliente
            // 
            lblBuscarCliente.AutoSize = true;
            lblBuscarCliente.Location = new Point(136, 114);
            lblBuscarCliente.Name = "lblBuscarCliente";
            lblBuscarCliente.Size = new Size(44, 15);
            lblBuscarCliente.TabIndex = 59;
            lblBuscarCliente.Text = "Cliente";
            // 
            // tbBuscarCliente
            // 
            tbBuscarCliente.Location = new Point(207, 111);
            tbBuscarCliente.Name = "tbBuscarCliente";
            tbBuscarCliente.Size = new Size(83, 23);
            tbBuscarCliente.TabIndex = 58;
            // 
            // btnBusarCliente
            // 
            btnBusarCliente.Location = new Point(42, 101);
            btnBusarCliente.Name = "btnBusarCliente";
            btnBusarCliente.Size = new Size(82, 40);
            btnBusarCliente.TabIndex = 60;
            btnBusarCliente.Text = "Buscar Cliente";
            btnBusarCliente.UseVisualStyleBackColor = true;
            btnBusarCliente.Click += btnBuscarCliente_Click;
            // 
            // lblBuscarProducto
            // 
            lblBuscarProducto.AutoSize = true;
            lblBuscarProducto.Location = new Point(136, 98);
            lblBuscarProducto.Name = "lblBuscarProducto";
            lblBuscarProducto.Size = new Size(59, 15);
            lblBuscarProducto.TabIndex = 62;
            lblBuscarProducto.Text = "Producto ";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(207, 95);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(83, 23);
            textBox1.TabIndex = 61;
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.Location = new Point(42, 85);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(82, 40);
            btnBuscarProducto.TabIndex = 63;
            btnBuscarProducto.Text = "Buscar Producto";
            btnBuscarProducto.UseVisualStyleBackColor = true;
            btnBuscarProducto.Click += btnBuscarProducto_Click;
            // 
            // gbProductos
            // 
            gbProductos.Controls.Add(lblBuscarProducto);
            gbProductos.Controls.Add(textBox1);
            gbProductos.Controls.Add(btnBuscarProducto);
            gbProductos.Controls.Add(lblHastaProductos);
            gbProductos.Controls.Add(lblDesdeProductos);
            gbProductos.Controls.Add(dtpDesdeProductos);
            gbProductos.Controls.Add(dtpHastaProductos);
            gbProductos.Controls.Add(lblRangoProductos);
            gbProductos.Controls.Add(lblProductosVendidos);
            gbProductos.Location = new Point(775, 410);
            gbProductos.Name = "gbProductos";
            gbProductos.Size = new Size(333, 146);
            gbProductos.TabIndex = 64;
            gbProductos.TabStop = false;
            // 
            // gbClientes
            // 
            gbClientes.Controls.Add(lblBuscarCliente);
            gbClientes.Controls.Add(tbBuscarCliente);
            gbClientes.Controls.Add(btnBusarCliente);
            gbClientes.Controls.Add(lblHastaClientes);
            gbClientes.Controls.Add(lblDesdeClientes);
            gbClientes.Controls.Add(dtpDesdeClientes);
            gbClientes.Controls.Add(dtpHastaClientes);
            gbClientes.Controls.Add(lblRangoClientes);
            gbClientes.Controls.Add(lblTotalVendidoCliente);
            gbClientes.Location = new Point(775, 230);
            gbClientes.Name = "gbClientes";
            gbClientes.Size = new Size(329, 158);
            gbClientes.TabIndex = 65;
            gbClientes.TabStop = false;
            // 
            // gbFacturas
            // 
            gbFacturas.Controls.Add(lblFacturaCliente);
            gbFacturas.Controls.Add(tbBuscarFacturaCliente);
            gbFacturas.Controls.Add(btnBuscarFactura);
            gbFacturas.Controls.Add(btnVolverListado);
            gbFacturas.Controls.Add(btnAbrir);
            gbFacturas.Controls.Add(lblHastaFacturas);
            gbFacturas.Controls.Add(lblDesdeFacturas);
            gbFacturas.Controls.Add(dtpDesdeFacturas);
            gbFacturas.Controls.Add(dtpHastaFacturas);
            gbFacturas.Controls.Add(lblRangoFacturas);
            gbFacturas.Controls.Add(lblListadoFac);
            gbFacturas.Location = new Point(775, 12);
            gbFacturas.Name = "gbFacturas";
            gbFacturas.Size = new Size(338, 179);
            gbFacturas.TabIndex = 66;
            gbFacturas.TabStop = false;
            // 
            // ReporteVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1114, 656);
            Controls.Add(gbFacturas);
            Controls.Add(gbClientes);
            Controls.Add(gbProductos);
            Controls.Add(dgvProductosVendidos);
            Controls.Add(dgvVentaCliente);
            Controls.Add(dgvFacturas);
            Controls.Add(gbMasAcciones);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ReporteVentas";
            Text = "Tienda Facil: Reporte de Ventas";
            gbMasAcciones.ResumeLayout(false);
            gbMasAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVentaCliente).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductosVendidos).EndInit();
            gbProductos.ResumeLayout(false);
            gbProductos.PerformLayout();
            gbClientes.ResumeLayout(false);
            gbClientes.PerformLayout();
            gbFacturas.ResumeLayout(false);
            gbFacturas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvFacturas;
        private DataGridView dgvVentaCliente;
        private DataGridView dgvProductosVendidos;
        private Label lblListadoFac;
        private Label lblTotalVendidoCliente;
        private Label lblProductosVendidos;
        private Label lblRangoProductos;
        private Label lblRangoFacturas;
        private Label lblRangoClientes;
        private DateTimePicker dtpHastaFacturas;
        private DateTimePicker dtpDesdeFacturas;
        private Label lblDesdeFacturas;
        private Label lblHastaFacturas;
        private Label lblHastaClientes;
        private Label lblDesdeClientes;
        private DateTimePicker dtpDesdeClientes;
        private DateTimePicker dtpHastaClientes;
        private Label lblHastaProductos;
        private Label lblDesdeProductos;
        private DateTimePicker dtpDesdeProductos;
        private DateTimePicker dtpHastaProductos;
        private Button btnAbrir;
        private Button btnVolverListado;
        private Label lblFacturaCliente;
        private TextBox tbBuscarFacturaCliente;
        private Button btnBuscarFactura;
        private Label lblBuscarCliente;
        private TextBox tbBuscarCliente;
        private Button btnBusarCliente;
        private Label lblBuscarProducto;
        private TextBox textBox1;
        private Button btnBuscarProducto;
        private GroupBox gbProductos;
        private GroupBox gbClientes;
        private GroupBox gbFacturas;
        private GroupBox gbMasAcciones;
        private Label lblMasAcciones;
        private Button btnVolver;
        private Button btnIrStock;
        private Button btnIrVentas;
    }
}