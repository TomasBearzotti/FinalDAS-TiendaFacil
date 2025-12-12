using Controladora;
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
    public partial class GestionarVentas : Form
    {
        private readonly ABM controladora = ABM.Instancia;
        private bool mostrandoCategorias = true;
        private int categoriaSeleccionadaId = -1;
        private List<dynamic> productosEnVenta = new List<dynamic>();
        private List<(int ProductoId, string Nombre, decimal PrecioUnitario, int Cantidad, decimal Total)> productosSeleccionados = new List<(int ProductoId, string Nombre, decimal PrecioUnitario, int Cantidad, decimal Total)>();

        public GestionarVentas()
        {
            InitializeComponent();
            ConfigurarDGV();
            CargarCategorias();
            CargarFacturas();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
            gbAccionesCat.Enabled = false;
            gbAccionesProd.Enabled = false;
        }

        private void ConfigurarDGV()
        {
            dgvCatProd.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatProd.MultiSelect = false;
            dgvCatProd.AutoGenerateColumns = false;
        }

        private void CargarCategorias()
        {
            dgvCatProd.DataSource = null;

            var categorias = controladora.ListarCategorias();

            dgvCatProd.Columns.Clear();
            dgvCatProd.Columns.Add("Codigo", "Código");
            dgvCatProd.Columns.Add("Nombre", "Nombre");
            dgvCatProd.Columns.Add("Descripcion", "Descripción");
            dgvCatProd.Columns.Add("TotalProductos", "Total Productos");

            foreach (var categoria in categorias)
            {
                int totalProductos = controladora.ListarProductos().Count(p => p.Categoria.Codigo == categoria.Codigo);
                dgvCatProd.Rows.Add(categoria.Codigo, categoria.Nombre, categoria.Descripcion, totalProductos);
            }

            mostrandoCategorias = true;
        }

        private void CargarProductos(int categoriaId)
        {
            dgvCatProd.Columns.Clear();
            dgvCatProd.DataSource = null;

            dgvCatProd.Columns.Add("Codigo", "Código");
            dgvCatProd.Columns.Add("Nombre", "Nombre");
            dgvCatProd.Columns.Add("Descripcion", "Descripción");
            dgvCatProd.Columns.Add("Stock", "Stock");
            dgvCatProd.Columns.Add("Precio", "Precio");

            var productos = controladora.ListarProductos()
                                        .Where(p => p.Categoria.Codigo == categoriaId).ToList();

            dgvCatProd.Rows.Clear();

            foreach (var producto in productos)
            {
                dgvCatProd.Rows.Add(producto.Codigo, producto.Nombre, producto.Descripcion, producto.Stock, producto.Precio);
            }
        }

        private void CargarClientes()
        {
            var clientes = controladora.ListarClientes();
            cbCliente.DataSource = clientes;
            cbCliente.DisplayMember = "Nombre";
            cbCliente.ValueMember = "Codigo";
        }

        private void CargarFacturas()
        {
            dgvFacturas.DataSource = null;

            var facturas = Controladora.GestionVentas.Instancia.ListarFacturas();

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
        #region Acciones Facuras
        //Boton Crear Venta
        private void btnCrearVenta_Click(object sender, EventArgs e)
        {
            CargarClientes();
            gbAccionesCat.Enabled = true;
            gbAccionesProd.Enabled = false;
            gbCompletar.Enabled = true;
            cbCliente.SelectedIndex = -1;
        }

        //Boton Modificar Venta
        private void btnModificarVenta_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvFacturas.SelectedRows[0];
                int numeroFactura = Convert.ToInt32(filaSeleccionada.Cells["Numero"].Value);

                var facturaSeleccionada = Controladora.GestionVentas.Instancia.ListarFacturas()
                    .FirstOrDefault(f => f.Numero == numeroFactura);

                if (facturaSeleccionada != null)
                {
                    cbCliente.DataSource = Controladora.ABM.Instancia.ListarClientes();
                    cbCliente.DisplayMember = "Nombre";
                    cbCliente.ValueMember = "Codigo";
                    cbCliente.SelectedValue = facturaSeleccionada.ClienteId;

                    dtpFechaFac.Value = facturaSeleccionada.Fecha;
                    lbProductos.Items.Clear();

                    foreach (var detalle in facturaSeleccionada.Detalles)
                    {
                        lbProductos.Items.Add($"{detalle.Producto.Nombre} - Cantidad: {detalle.Cantidad} - Total: ${detalle.PrecioUnitario * detalle.Cantidad:C}");
                    }

                    gbAccionesVentas.Enabled = false;
                    gbAccionesCat.Enabled = true;
                    gbCompletar.Enabled = true;
                    lblAgrMod.Visible = true;
                }
                else
                {
                    MessageBox.Show("Factura no encontrada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una factura para modificar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Botón Eliminar Venta
        private void btnEliminarVenta_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvFacturas.SelectedRows[0];
                int numeroFactura = Convert.ToInt32(filaSeleccionada.Cells["Numero"].Value);

                var confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar esta factura?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    string resultado = Controladora.GestionVentas.Instancia.EliminarFactura(numeroFactura);

                    MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarFacturas();
                }
                else
                {
                    MessageBox.Show("Seleccione una factura para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        //Boton Abrir Factura
        private void btnAbrirFactura_Click(object sender, EventArgs e)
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

        //Boton Volver Listado
        private void btnVolverListado_Click(object sender, EventArgs e)
        {
            CargarFacturas();
        }
        #endregion

        #region Acciones Producto
        // Boton Entrar Cat
        private void btnEntrarCat_Click(object sender, EventArgs e)
        {
            if (dgvCatProd.CurrentRow != null && mostrandoCategorias)
            {
                categoriaSeleccionadaId = Convert.ToInt32(dgvCatProd.CurrentRow.Cells["Codigo"].Value);
                CargarProductos(categoriaSeleccionadaId);
                gbAccionesCat.Enabled = false;
                gbAccionesProd.Enabled = true;
            }
        }

        // Boton Volver Cat
        private void btnVolverCat_Click(object sender, EventArgs e)
        {
                categoriaSeleccionadaId = -1;
                CargarCategorias();
                gbAccionesCat.Enabled = true;
                gbAccionesProd.Enabled = false;

        }

        
        // Boton Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dgvCatProd.SelectedRows.Count > 0)
            {
                var filaSeleccionada = dgvCatProd.SelectedRows[0];

                var productoId = Convert.ToInt32(filaSeleccionada.Cells["Codigo"].Value);
                var nombreProducto = filaSeleccionada.Cells["Nombre"].Value.ToString();
                var precioUnitario = Convert.ToDecimal(filaSeleccionada.Cells["Precio"].Value);
                var stockDisponible = Convert.ToInt32(filaSeleccionada.Cells["Stock"].Value);

                if (string.IsNullOrWhiteSpace(tbCantProdu.Text) || !int.TryParse(tbCantProdu.Text, out int cantidadSolicitada) || cantidadSolicitada <= 0)
                {
                    MessageBox.Show("Por favor, ingrese una cantidad válida mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cantidadSolicitada > stockDisponible)
                {
                    MessageBox.Show($"No hay suficiente stock de {nombreProducto}. Stock disponible: {stockDisponible}.", "Error de stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var productoExistente = productosSeleccionados.FirstOrDefault(p => p.ProductoId == productoId);

                if (productoExistente.ProductoId != 0)
                {

                    productoExistente.Cantidad += cantidadSolicitada;
                    productoExistente.Total = productoExistente.PrecioUnitario * productoExistente.Cantidad;
                }
                else
                {
                    decimal precioTotal = precioUnitario * cantidadSolicitada;
                    productosSeleccionados.Add((productoId, nombreProducto, precioUnitario, cantidadSolicitada, precioTotal));
                }

                ActualizarListBox();
            }
            else
            {
                MessageBox.Show("Seleccione un producto para agregar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarListBox()
        {
            lbProductos.Items.Clear();

            foreach (var producto in productosSeleccionados)
            {
                lbProductos.Items.Add($"{producto.Nombre} - Cantidad: {producto.Cantidad} - Total: ${producto.Total:C}");
            }
        }

        //Boton Modificar
        private void btnModificar_Click(object sender, EventArgs e)
        {

            if (lbProductos.SelectedItem != null)
            {
                var productoSeleccionado = lbProductos.SelectedItem.ToString();
                string nombreProducto = productoSeleccionado.Split('-')[0].Trim();

                var productoExistente = productosSeleccionados.FirstOrDefault(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

                if (productoExistente.Nombre != null)
                {
                    int nuevaCantidad = Convert.ToInt32(tbCantProdu.Text);

                    if (nuevaCantidad <= 0)
                    {
                        MessageBox.Show("La cantidad debe ser mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var productoEnBaseDeDatos = Controladora.ABM.Instancia.ListarProductos()
                        .FirstOrDefault(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

                    if (productoEnBaseDeDatos == null)
                    {
                        MessageBox.Show($"El producto '{nombreProducto}' no se encuentra en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (nuevaCantidad > productoEnBaseDeDatos.Stock)
                    {
                        MessageBox.Show($"No hay suficiente stock para '{nombreProducto}'. Stock disponible: {productoEnBaseDeDatos.Stock}.", "Error de stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var indice = productosSeleccionados.FindIndex(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

                    productosSeleccionados[indice] = (
                        productoExistente.ProductoId,
                        productoExistente.Nombre,
                        productoExistente.PrecioUnitario,
                        nuevaCantidad,
                        productoExistente.PrecioUnitario * nuevaCantidad
                    );

                    ActualizarListBox();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado en la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para modificar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lbProductos.SelectedItem != null)
            {
                var productoSeleccionado = lbProductos.SelectedItem.ToString();
                string nombreProducto = productoSeleccionado.Split('-')[0].Trim();

                var productoExistente = productosSeleccionados.FirstOrDefault(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

                if (productoExistente.Nombre != null)
                {
                    productosSeleccionados.Remove(productoExistente);
                    ActualizarListBox();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado en la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                string resultado;

                var nuevaFactura = new Factura
                {
                    ClienteId = Convert.ToInt32(cbCliente.SelectedValue),
                    Fecha = dtpFechaFac.Value
                };

                var productosSeleccionados = new List<(int ProductoId, int Cantidad)>();

                foreach (var item in lbProductos.Items)
                {
                    string[] partes = item.ToString().Split('-');
                    string nombreProducto = partes[0].Trim();
                    string cantidadTexto = partes[1].Trim();
                    int cantidad = 0;

                    if (cantidadTexto.StartsWith("Cantidad:"))
                    {
                        cantidad = Convert.ToInt32(cantidadTexto.Replace("Cantidad:", "").Trim());
                    }
                    else
                    {
                        MessageBox.Show($"Formato de cantidad incorrecto para el producto '{nombreProducto}'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var productoSeleccionado = Controladora.ABM.Instancia.ListarProductos()
                        .FirstOrDefault(p => p.Nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase));

                    if (productoSeleccionado != null)
                    {
                        int productoId = productoSeleccionado.Codigo;

                        if (productoSeleccionado.Stock < cantidad)
                        {
                            MessageBox.Show($"No hay suficiente stock para {productoSeleccionado.Nombre}. Stock disponible: {productoSeleccionado.Stock}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        productosSeleccionados.Add((productoId, cantidad));
                    }
                    else
                    {
                        MessageBox.Show($"Producto '{nombreProducto}' no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (!productosSeleccionados.Any())
                {
                    MessageBox.Show("Debe seleccionar al menos un producto para crear la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                resultado = Controladora.GestionVentas.Instancia.RegistrarVenta(
                    Convert.ToInt32(cbCliente.SelectedValue),
                    productosSeleccionados
                );

                MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarFacturas();
                gbAccionesCat.Enabled = true;
                gbAccionesProd.Enabled = true;
                gbCompletar.Enabled = false;
                lblAgrMod.Visible = false;
            }
        }

        //Boton Buscar Cat
        private void btnBuscarCat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbBuscarCat.Text))
            {
                MessageBox.Show("Ingrese un nombre para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var regexNombre = new Regex(@"^[a-zA-Z0-9\s]+$");

            if (!regexNombre.IsMatch(tbBuscarCat.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido (letras, números y espacios).", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvCatProd.Rows)
            {
                if (row.Cells["Nombre"]?.Value != null)
                {
                    if (row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscarCat.Text.ToLower()))
                    {
                    }
                    else
                    {
                        row.Selected = false;
                    }
                }
            }
        }

        //Boton Buscar Producto
        private void btnBuscarProd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbBuscarProd.Text))
            {
                MessageBox.Show("Ingrese un nombre para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var regexNombre = new Regex(@"^[a-zA-Z0-9\s]+$");

            if (!regexNombre.IsMatch(tbBuscarProd.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido (letras, números y espacios).", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (DataGridViewRow row in dgvCatProd.Rows)
            {
                if (row.Cells["Nombre"]?.Value != null)
                {
                    if (row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscarProd.Text.ToLower()))
                    {
                        row.Selected = true;
                    }
                    else
                    {
                        row.Selected = false;
                    }
                }
            }
        }
#endregion
        
        //Boton Volver Menu Principal
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }

        private bool ValidarCampos()
        {
            if (cbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (lbProductos.Items.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (dtpFechaFac.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha no puede ser mayor al día de hoy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            tbBuscarCat.Clear();
            tbBuscarProd.Clear();
            lbProductos.Items.Clear();
            cbCliente.SelectedIndex = -1;
            dtpFechaFac.Value = DateTime.Now;
        }
    }
}
