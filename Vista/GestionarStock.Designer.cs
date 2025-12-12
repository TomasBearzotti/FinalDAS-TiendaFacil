namespace Vista
{
    partial class GestionarStock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionarStock));
            dgvCatProdStock = new DataGridView();
            lblAcciones = new Label();
            btnRestar = new Button();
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
            tbStock = new TextBox();
            lblStock = new Label();
            gbAccionesProd = new GroupBox();
            lbProduc = new Label();
            lbAccionesProd = new Label();
            tbBuscarProd = new TextBox();
            btnBuscarProd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCatProdStock).BeginInit();
            gbAccionesCat.SuspendLayout();
            gbCompletar.SuspendLayout();
            gbAccionesProd.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCatProdStock
            // 
            dgvCatProdStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatProdStock.Location = new Point(19, 25);
            dgvCatProdStock.Name = "dgvCatProdStock";
            dgvCatProdStock.Size = new Size(779, 327);
            dgvCatProdStock.TabIndex = 0;
            // 
            // lblAcciones
            // 
            lblAcciones.AutoSize = true;
            lblAcciones.Font = new Font("Segoe UI", 13F);
            lblAcciones.Location = new Point(111, 0);
            lblAcciones.Name = "lblAcciones";
            lblAcciones.Size = new Size(171, 25);
            lblAcciones.TabIndex = 1;
            lblAcciones.Text = "Acciones Categorias";
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(94, 32);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(82, 40);
            btnRestar.TabIndex = 2;
            btnRestar.Text = "Restar";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(182, 33);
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
            btnBuscarCat.Location = new Point(94, 33);
            btnBuscarCat.Name = "btnBuscarCat";
            btnBuscarCat.Size = new Size(82, 40);
            btnBuscarCat.TabIndex = 5;
            btnBuscarCat.Text = "Buscar";
            btnBuscarCat.UseVisualStyleBackColor = true;
            btnBuscarCat.Click += btnBuscarCat_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(288, 33);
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
            lblCatBuscar.Location = new Point(201, 32);
            lblCatBuscar.Name = "lblCatBuscar";
            lblCatBuscar.Size = new Size(58, 15);
            lblCatBuscar.TabIndex = 8;
            lblCatBuscar.Text = "Categoria";
            // 
            // tbBuscarCat
            // 
            tbBuscarCat.Location = new Point(182, 50);
            tbBuscarCat.Name = "tbBuscarCat";
            tbBuscarCat.Size = new Size(100, 23);
            tbBuscarCat.TabIndex = 7;
            // 
            // gbAccionesCat
            // 
            gbAccionesCat.Controls.Add(btnEntrarCat);
            gbAccionesCat.Controls.Add(lblCatBuscar);
            gbAccionesCat.Controls.Add(tbBuscarCat);
            gbAccionesCat.Controls.Add(btnVolver);
            gbAccionesCat.Controls.Add(btnBuscarCat);
            gbAccionesCat.Controls.Add(lblAcciones);
            gbAccionesCat.Location = new Point(19, 371);
            gbAccionesCat.Name = "gbAccionesCat";
            gbAccionesCat.Size = new Size(404, 94);
            gbAccionesCat.TabIndex = 9;
            gbAccionesCat.TabStop = false;
            // 
            // btnEntrarCat
            // 
            btnEntrarCat.Location = new Point(6, 33);
            btnEntrarCat.Name = "btnEntrarCat";
            btnEntrarCat.Size = new Size(82, 40);
            btnEntrarCat.TabIndex = 9;
            btnEntrarCat.Text = "Entrar a Categoria";
            btnEntrarCat.UseVisualStyleBackColor = true;
            btnEntrarCat.Click += btnEntrarCat_Click;
            // 
            // btnVolverCat
            // 
            btnVolverCat.Location = new Point(463, 33);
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
            lblAgrMod.Location = new Point(56, 0);
            lblAgrMod.Name = "lblAgrMod";
            lblAgrMod.Size = new Size(73, 20);
            lblAgrMod.TabIndex = 18;
            lblAgrMod.Text = "Modificar";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(6, 84);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(105, 84);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // gbCompletar
            // 
            gbCompletar.Controls.Add(tbStock);
            gbCompletar.Controls.Add(lblStock);
            gbCompletar.Controls.Add(btnGuardar);
            gbCompletar.Controls.Add(btnCancelar);
            gbCompletar.Controls.Add(lblAgrMod);
            gbCompletar.Location = new Point(813, 133);
            gbCompletar.Name = "gbCompletar";
            gbCompletar.Size = new Size(186, 125);
            gbCompletar.TabIndex = 21;
            gbCompletar.TabStop = false;
            // 
            // tbStock
            // 
            tbStock.Location = new Point(80, 41);
            tbStock.Name = "tbStock";
            tbStock.Size = new Size(100, 23);
            tbStock.TabIndex = 22;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(20, 44);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(36, 15);
            lblStock.TabIndex = 21;
            lblStock.Text = "Stock";
            // 
            // gbAccionesProd
            // 
            gbAccionesProd.Controls.Add(lbProduc);
            gbAccionesProd.Controls.Add(lbAccionesProd);
            gbAccionesProd.Controls.Add(tbBuscarProd);
            gbAccionesProd.Controls.Add(btnVolverCat);
            gbAccionesProd.Controls.Add(btnModificar);
            gbAccionesProd.Controls.Add(btnBuscarProd);
            gbAccionesProd.Controls.Add(btnAgregar);
            gbAccionesProd.Controls.Add(btnRestar);
            gbAccionesProd.Location = new Point(447, 371);
            gbAccionesProd.Name = "gbAccionesProd";
            gbAccionesProd.Size = new Size(552, 94);
            gbAccionesProd.TabIndex = 22;
            gbAccionesProd.TabStop = false;
            // 
            // lbProduc
            // 
            lbProduc.AutoSize = true;
            lbProduc.Location = new Point(377, 32);
            lbProduc.Name = "lbProduc";
            lbProduc.Size = new Size(56, 15);
            lbProduc.TabIndex = 23;
            lbProduc.Text = "Producto";
            // 
            // lbAccionesProd
            // 
            lbAccionesProd.AutoSize = true;
            lbAccionesProd.Font = new Font("Segoe UI", 13F);
            lbAccionesProd.Location = new Point(158, 0);
            lbAccionesProd.Name = "lbAccionesProd";
            lbAccionesProd.Size = new Size(208, 25);
            lbAccionesProd.TabIndex = 23;
            lbAccionesProd.Text = "Acciones Producto Stock";
            // 
            // tbBuscarProd
            // 
            tbBuscarProd.Location = new Point(357, 50);
            tbBuscarProd.Name = "tbBuscarProd";
            tbBuscarProd.Size = new Size(100, 23);
            tbBuscarProd.TabIndex = 10;
            // 
            // btnBuscarProd
            // 
            btnBuscarProd.Location = new Point(269, 33);
            btnBuscarProd.Name = "btnBuscarProd";
            btnBuscarProd.Size = new Size(82, 40);
            btnBuscarProd.TabIndex = 23;
            btnBuscarProd.Text = "Buscar";
            btnBuscarProd.UseVisualStyleBackColor = true;
            btnBuscarProd.Click += btnBuscarProd_Click;
            // 
            // GestionarStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1016, 477);
            Controls.Add(gbAccionesProd);
            Controls.Add(gbCompletar);
            Controls.Add(gbAccionesCat);
            Controls.Add(dgvCatProdStock);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "GestionarStock";
            Text = "Tienda Facil: Gestion de Stock";
            ((System.ComponentModel.ISupportInitialize)dgvCatProdStock).EndInit();
            gbAccionesCat.ResumeLayout(false);
            gbAccionesCat.PerformLayout();
            gbCompletar.ResumeLayout(false);
            gbCompletar.PerformLayout();
            gbAccionesProd.ResumeLayout(false);
            gbAccionesProd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCatProdStock;
        private Label lblAcciones;
        private Button btnRestar;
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
        private Label lbProduc;
        private Label lbAccionesProd;
        private TextBox tbStock;
        private Label lblStock;
    }
}