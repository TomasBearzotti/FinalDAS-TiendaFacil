namespace Vista
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminClientes adminClientes = new AdminClientes();
            adminClientes.FormClosed += (s, args) => this.Show();
            adminClientes.Show();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminProveedores adminProveedores = new AdminProveedores();
            adminProveedores.FormClosed += (s, args) => this.Show();
            adminProveedores.Show();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminProductos adminProductos = new AdminProductos();
            adminProductos.FormClosed += (s, args) => this.Show();
            adminProductos.Show();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            this.Hide();
            GestionarStock gestionarStock = new GestionarStock();
            gestionarStock.FormClosed += (s, args) => this.Show();
            gestionarStock.Show();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            this.Hide();
            GestionarVentas gestionarVentas = new GestionarVentas();
            gestionarVentas.FormClosed += (s, args) => this.Show();
            gestionarVentas.Show();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReporteVentas reporteVentas = new ReporteVentas();
            reporteVentas.FormClosed += (s, args) => this.Show();
            reporteVentas.Show();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            var confirmacion = MessageBox.Show(
                "¿Está seguro de que desea cerrar el programa?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
