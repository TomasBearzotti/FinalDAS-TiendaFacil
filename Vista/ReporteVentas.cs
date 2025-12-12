using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista
{
    public partial class ReporteVentas : Form
    {
        public ReporteVentas()
        {
            InitializeComponent();
            ActualizarFacturas();
            ActualizarVentasPorCliente();
            ActualizarProductosVendidos();

            dtpDesdeFacturas.Value = new DateTime(2020, 1, 1);
            dtpHastaFacturas.Value = DateTime.Now;

            dtpDesdeClientes.Value = new DateTime(2020, 1, 1);
            dtpHastaClientes.Value = DateTime.Now;

            dtpDesdeProductos.Value = new DateTime(2020, 1, 1);
            dtpHastaProductos.Value = DateTime.Now;
        }

        private void ActualizarFacturas()
        {
            dgvFacturas.DataSource = null;

            var facturas = Controladora.GestionVentas.Instancia.ListarFacturas()
                .Where(f => f.Fecha >= dtpDesdeFacturas.Value && f.Fecha <= dtpHastaFacturas.Value)
                .ToList();

            dgvFacturas.Columns.Clear();
            dgvFacturas.Columns.Add("Numero", "Código");
            dgvFacturas.Columns.Add("Fecha", "Fecha");
            dgvFacturas.Columns.Add("Cliente", "Cliente");
            dgvFacturas.Columns.Add("PrecioFinal", "Precio Final");

            foreach (var factura in facturas)
            {
                dgvFacturas.Rows.Add(factura.Numero, factura.Fecha.ToString("dd/MM/yyyy"), factura.Cliente.Nombre, factura.Total.ToString("C"));
            }
        }

        private void CargarDetalleFactura(Factura factura)
        {
            dgvFacturas.Rows.Clear();
            dgvFacturas.Columns.Clear();
            dgvFacturas.Columns.Add("Producto", "Producto");
            dgvFacturas.Columns.Add("Cantidad", "Cantidad");
            dgvFacturas.Columns.Add("PrecioUnitario", "Precio Unitario");
            dgvFacturas.Columns.Add("Subtotal", "Subtotal");

            foreach (var detalle in factura.Detalles)
            {
                dgvFacturas.Rows.Add(
                    detalle.Producto.Nombre,             
                    detalle.Cantidad,                  
                    detalle.PrecioUnitario.ToString("C2"), 
                    (detalle.Cantidad * detalle.PrecioUnitario).ToString("C2") 
                );
            }
        }

        private void ActualizarVentasPorCliente()
        {
            dgvVentaCliente.DataSource = null; 
            dgvVentaCliente.Columns.Clear();
            dgvVentaCliente.Columns.Add("Nombre", "Nombre");
            dgvVentaCliente.Columns.Add("DNIoCUIT", "DNI/CUIT");
            dgvVentaCliente.Columns.Add("Contacto", "Contacto");
            dgvVentaCliente.Columns.Add("ProductosComprados", "Productos Comprados");


            var clientesVentas = Controladora.ReporteVentas.Instancia.ListarClientesConVentas(
                dtpDesdeClientes.Value, dtpHastaClientes.Value);

            var clientesOrdenados = clientesVentas
                .OrderByDescending(c => c.ProductosComprados)
                .ToList();

            foreach (var cliente in clientesOrdenados)
            {
                dgvVentaCliente.Rows.Add(
                    cliente.Nombre,
                    cliente.DNI ?? cliente.CUIT, 
                    cliente.Contacto,
                    cliente.ProductosComprados
                );
            }
        }

        private void ActualizarProductosVendidos()
        {
            dgvProductosVendidos.DataSource = null;
            dgvProductosVendidos.Columns.Clear();
            dgvProductosVendidos.Columns.Add("Nombre", "Nombre");
            dgvProductosVendidos.Columns.Add("Descripcion", "Descripción");
            dgvProductosVendidos.Columns.Add("CantidadVendida", "Cantidad Vendida");

            var productosVendidos = Controladora.ReporteVentas.Instancia.ListarProductosMasVendidos(
                dtpDesdeProductos.Value, dtpHastaProductos.Value);

            foreach (var producto in productosVendidos)
            {
                dgvProductosVendidos.Rows.Add(
                    producto.Nombre,
                    producto.Descripcion,
                    producto.CantidadVendida
                );
            }
        }

        #region DateTimePicker
        // Evento cuando el valor de fecha de facturas "Desde" cambia
        private void dtpDesdeFacturas_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Desde" no supere "Hasta"
            if (dtpDesdeFacturas.Value > dtpHastaFacturas.Value)
            {
                dtpDesdeFacturas.Value = dtpHastaFacturas.Value; // Ajustar "Desde" al límite de "Hasta"
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarFacturas();
        }

        // Evento cuando el valor de fecha de facturas "Hasta" cambia
        private void dtpHastaFacturas_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Hasta" no sea anterior a "Desde"
            if (dtpHastaFacturas.Value < dtpDesdeFacturas.Value)
            {
                dtpHastaFacturas.Value = dtpDesdeFacturas.Value; // Ajustar "Hasta" al límite de "Desde"
                MessageBox.Show("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarFacturas();
        }

        // Evento cuando el valor de fecha de clientes "Desde" cambia
        private void dtpDesdeClientes_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Desde" no supere "Hasta"
            if (dtpDesdeClientes.Value > dtpHastaClientes.Value)
            {
                dtpDesdeClientes.Value = dtpHastaClientes.Value;
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarVentasPorCliente();
        }

        // Evento cuando el valor de fecha de clientes "Hasta" cambia
        private void dtpHastaClientes_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Hasta" no sea anterior a "Desde"
            if (dtpHastaClientes.Value < dtpDesdeClientes.Value)
            {
                dtpHastaClientes.Value = dtpDesdeClientes.Value;
                MessageBox.Show("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarVentasPorCliente();
        }

        // Evento cuando el valor de fecha de productos "Desde" cambia
        private void dtpDesdeProductos_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Desde" no supere "Hasta"
            if (dtpDesdeProductos.Value > dtpHastaProductos.Value)
            {
                dtpDesdeProductos.Value = dtpHastaProductos.Value;
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarProductosVendidos();
        }

        // Evento cuando el valor de fecha de productos "Hasta" cambia
        private void dtpHastaProductos_ValueChanged(object sender, EventArgs e)
        {
            // Asegurarse de que "Hasta" no sea anterior a "Desde"
            if (dtpHastaProductos.Value < dtpDesdeProductos.Value)
            {
                dtpHastaProductos.Value = dtpDesdeProductos.Value;
                MessageBox.Show("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ActualizarProductosVendidos();
        }
        #endregion

        // Boton Abrir
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvFacturas.SelectedRows[0];
                int numeroFactura = Convert.ToInt32(filaSeleccionada.Cells["Numero"].Value);

                var factura = Controladora.GestionVentas.Instancia.ListarFacturas()
                    .FirstOrDefault(f => f.Numero == numeroFactura);

                if (factura == null)
                {
                    MessageBox.Show("Factura no encontrada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    CargarDetalleFactura(factura);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una factura para ver los detalles.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Boton Volver Listado
        private void btnVolverListado_Click(object sender, EventArgs e)
        {
            ActualizarFacturas();
        }

        // Boton Buscar Factura
        private void btnBuscarFactura_Click(object sender, EventArgs e)
        {
            var regexNombre = new Regex(@"^[a-zA-Z\s]+$");
            if (string.IsNullOrWhiteSpace(tbBuscarFacturaCliente.Text))
            {
                MessageBox.Show("Ingrese un nombre de cliente para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!regexNombre.IsMatch(tbBuscarFacturaCliente.Text))
            {
                MessageBox.Show("El nombre ingresado no es válido. Use solo letras y espacios.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvFacturas.Rows)
            {
                if (row.Cells["Cliente"].Value != null &&
                    row.Cells["Cliente"].Value.ToString().ToLower().Contains(tbBuscarFacturaCliente.Text.ToLower()))
                {
                    row.Selected = true;
                }
                else
                {
                    row.Selected = false;
                }
            }
        }

        // Boton Buscar Cliente
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            var regexNombre = new Regex(@"^[a-zA-Z\s]+$");
            if (string.IsNullOrWhiteSpace(tbBuscarCliente.Text))
            {
                MessageBox.Show("Ingrese un nombre de cliente para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!regexNombre.IsMatch(tbBuscarCliente.Text))
            {
                MessageBox.Show("El nombre ingresado no es válido. Use solo letras y espacios.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvVentaCliente.Rows)
            {
                if (row.Cells["Nombre"].Value != null &&
                    row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscarCliente.Text.ToLower()))
                {
                    row.Selected = true;
                }
                else
                {
                    row.Selected = false;
                }
            }
        }

        // Boton Buscar Producto
        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            var regexNombre = new Regex(@"^[a-zA-Z\s]+$");
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Ingrese un nombre de producto para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!regexNombre.IsMatch(textBox1.Text))
            {
                MessageBox.Show("El nombre ingresado no es válido. Use solo letras y espacios.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvProductosVendidos.Rows)
            {
                if (row.Cells["Nombre"].Value != null &&
                    row.Cells["Nombre"].Value.ToString().ToLower().Contains(textBox1.Text.ToLower()))
                {
                    row.Selected = true;
                }
                else
                {
                    row.Selected = false;
                }
            }
        }

        // Boton Ir Ventas
        private void btnIrVentas_Click(object sender, EventArgs e)
        {

            this.Hide();
            var gestionarVentas = new GestionarVentas();
            gestionarVentas.Show();
        }

        // Boton Ir Stock
        private void btnIrStock_Click(object sender, EventArgs e)
        {
            this.Hide();
            var gestionarStock = new GestionarStock();
            gestionarStock.Show();
        }

        // Boton Volver Menu Principal
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }
    }
}