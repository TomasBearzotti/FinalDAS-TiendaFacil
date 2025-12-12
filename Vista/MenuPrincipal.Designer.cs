namespace Vista
{
    partial class MenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            btnClientes = new Button();
            btnProveedores = new Button();
            btnProductos = new Button();
            lblAdmin = new Label();
            lblGestion = new Label();
            btnStock = new Button();
            btnVentas = new Button();
            lblGenerar = new Label();
            btnReporte = new Button();
            gbAdmin = new GroupBox();
            gbAdministrar = new GroupBox();
            gbGenerar = new GroupBox();
            btnCerrar = new Button();
            pictureBox1 = new PictureBox();
            lblMenuPrincipal = new Label();
            lblMasAcciones = new Label();
            gbMasAcciones = new GroupBox();
            gbAdmin.SuspendLayout();
            gbAdministrar.SuspendLayout();
            gbGenerar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbMasAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(13, 23);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(86, 23);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.Location = new Point(13, 52);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(86, 23);
            btnProveedores.TabIndex = 1;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = true;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(13, 81);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(86, 23);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 11F);
            lblAdmin.Location = new Point(13, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(86, 20);
            lblAdmin.TabIndex = 3;
            lblAdmin.Text = "Administrar";
            // 
            // lblGestion
            // 
            lblGestion.AutoSize = true;
            lblGestion.Font = new Font("Segoe UI", 11F);
            lblGestion.Location = new Point(15, 0);
            lblGestion.Name = "lblGestion";
            lblGestion.Size = new Size(80, 20);
            lblGestion.TabIndex = 4;
            lblGestion.Text = "Gestion de";
            // 
            // btnStock
            // 
            btnStock.Location = new Point(15, 23);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(80, 23);
            btnStock.TabIndex = 5;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = true;
            btnStock.Click += btnStock_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(15, 52);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(80, 23);
            btnVentas.TabIndex = 6;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // lblGenerar
            // 
            lblGenerar.AutoSize = true;
            lblGenerar.Font = new Font("Segoe UI", 11F);
            lblGenerar.Location = new Point(26, 3);
            lblGenerar.Name = "lblGenerar";
            lblGenerar.Size = new Size(61, 20);
            lblGenerar.TabIndex = 7;
            lblGenerar.Text = "Generar";
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(6, 26);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(103, 42);
            btnReporte.TabIndex = 8;
            btnReporte.Text = "Reporte de Ventas";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // gbAdmin
            // 
            gbAdmin.Controls.Add(lblAdmin);
            gbAdmin.Controls.Add(btnProductos);
            gbAdmin.Controls.Add(btnProveedores);
            gbAdmin.Controls.Add(btnClientes);
            gbAdmin.Location = new Point(12, 340);
            gbAdmin.Name = "gbAdmin";
            gbAdmin.Size = new Size(113, 114);
            gbAdmin.TabIndex = 9;
            gbAdmin.TabStop = false;
            // 
            // gbAdministrar
            // 
            gbAdministrar.Controls.Add(btnVentas);
            gbAdministrar.Controls.Add(btnStock);
            gbAdministrar.Controls.Add(lblGestion);
            gbAdministrar.Location = new Point(131, 360);
            gbAdministrar.Name = "gbAdministrar";
            gbAdministrar.Size = new Size(110, 84);
            gbAdministrar.TabIndex = 10;
            gbAdministrar.TabStop = false;
            // 
            // gbGenerar
            // 
            gbGenerar.Controls.Add(btnReporte);
            gbGenerar.Controls.Add(lblGenerar);
            gbGenerar.Location = new Point(247, 360);
            gbGenerar.Name = "gbGenerar";
            gbGenerar.Size = new Size(115, 84);
            gbGenerar.TabIndex = 11;
            gbGenerar.TabStop = false;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(17, 29);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(99, 43);
            btnCerrar.TabIndex = 12;
            btnCerrar.Text = "Cerrar Programa";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(501, 303);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // lblMenuPrincipal
            // 
            lblMenuPrincipal.AutoSize = true;
            lblMenuPrincipal.Font = new Font("Segoe UI", 16F);
            lblMenuPrincipal.Location = new Point(189, 318);
            lblMenuPrincipal.Name = "lblMenuPrincipal";
            lblMenuPrincipal.Size = new Size(156, 30);
            lblMenuPrincipal.TabIndex = 14;
            lblMenuPrincipal.Text = "Menu Principal";
            // 
            // lblMasAcciones
            // 
            lblMasAcciones.AutoSize = true;
            lblMasAcciones.Font = new Font("Segoe UI", 11F);
            lblMasAcciones.Location = new Point(17, 3);
            lblMasAcciones.Name = "lblMasAcciones";
            lblMasAcciones.Size = new Size(99, 20);
            lblMasAcciones.TabIndex = 15;
            lblMasAcciones.Text = "Mas Acciones";
            // 
            // gbMasAcciones
            // 
            gbMasAcciones.Controls.Add(lblMasAcciones);
            gbMasAcciones.Controls.Add(btnCerrar);
            gbMasAcciones.Location = new Point(368, 360);
            gbMasAcciones.Name = "gbMasAcciones";
            gbMasAcciones.Size = new Size(134, 84);
            gbMasAcciones.TabIndex = 16;
            gbMasAcciones.TabStop = false;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 464);
            Controls.Add(gbMasAcciones);
            Controls.Add(lblMenuPrincipal);
            Controls.Add(pictureBox1);
            Controls.Add(gbGenerar);
            Controls.Add(gbAdministrar);
            Controls.Add(gbAdmin);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MenuPrincipal";
            Text = "Tienda Facil: Menu Principal";
            gbAdmin.ResumeLayout(false);
            gbAdmin.PerformLayout();
            gbAdministrar.ResumeLayout(false);
            gbAdministrar.PerformLayout();
            gbGenerar.ResumeLayout(false);
            gbGenerar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbMasAcciones.ResumeLayout(false);
            gbMasAcciones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClientes;
        private Button btnProveedores;
        private Button btnProductos;
        private Label lblAdmin;
        private Label lblGestion;
        private Button btnStock;
        private Button btnVentas;
        private Label lblGenerar;
        private Button btnReporte;
        private GroupBox gbAdmin;
        private GroupBox gbAdministrar;
        private GroupBox gbGenerar;
        private Button btnCerrar;
        private PictureBox pictureBox1;
        private Label lblMenuPrincipal;
        private Label lblMasAcciones;
        private GroupBox gbMasAcciones;
    }
}
