using Controladora;
using Modelo;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Vista
{
    public partial class AdminProductos : Form
    {
        private readonly ABM controladora = ABM.Instancia;
        private bool mostrandoCategorias = true;
        private int categoriaSeleccionadaId = -1;

        public AdminProductos()
        {
            InitializeComponent();
            ConfigurarDGV();
            CargarCategorias();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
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
            lblAcciones.Text = "Acciones Categorias";
        }

        private void CargarProductos(int categoriaId)
        {
            CargarProveedores();
            dgvCatProd.Columns.Clear();
            dgvCatProd.DataSource = null;

            dgvCatProd.Columns.Add("Codigo", "Código");
            dgvCatProd.Columns.Add("Nombre", "Nombre");
            dgvCatProd.Columns.Add("Descripcion", "Descripción");
            dgvCatProd.Columns.Add("Proveedor", "Proveedor");
            dgvCatProd.Columns.Add("Precio", "Precio");

            var productos = controladora.ListarProductos()
                            .Where(p => p.Categoria.Codigo == categoriaId).ToList();

            dgvCatProd.Rows.Clear();

            foreach (var producto in productos)
            {
                dgvCatProd.Rows.Add(
                    producto.Codigo,
                    producto.Nombre,
                    producto.Descripcion,
                    producto.Proveedor.Nombre,
                    producto.Precio
                );
            }

            mostrandoCategorias = false;
            lblAcciones.Text = "Acciones Productos";
        }

        private void CargarProveedores()
        {
            var proveedores = controladora.ListarProveedores();

            cbProveedor.DataSource = proveedores;
            cbProveedor.DisplayMember = "Nombre";
            cbProveedor.ValueMember = "Codigo";
            cbProveedor.SelectedIndex = -1;
        }

        //Boton Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblAgrMod.Text = "Agregar";
            lblAgrMod.Visible = true;
            gbCompletar.Enabled = true;
            gbAcciones.Enabled = false;

            if (mostrandoCategorias)
            {
                lblPrecio.Visible = false;
                tbPrecio.Visible = false;
                cbProveedor.Visible = false;
                lblProveedor.Visible = false;
            }
            else
            {
                lblPrecio.Visible = true;
                tbPrecio.Visible = true;
                cbProveedor.Visible = true;
                lblProveedor.Visible = true;
                CargarProveedores();
            }
        }

        //Boton Modificar
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCatProd.SelectedRows.Count > 0)
            {
                lblAgrMod.Text = "Modificar";
                lblAgrMod.Visible = true;
                gbCompletar.Enabled = true;
                gbAcciones.Enabled = false;

                var filaSeleccionada = dgvCatProd.SelectedRows[0];

                if (mostrandoCategorias)
                {
                    tbNombre.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
                    tbDescripcion.Text = filaSeleccionada.Cells["Descripcion"].Value.ToString();
                    lblPrecio.Visible = false;
                    tbPrecio.Visible = false;
                    cbProveedor.Visible = false;
                    lblProveedor.Visible = false;
                }
                else
                {
                    tbNombre.Text = filaSeleccionada.Cells["Nombre"].Value.ToString();
                    tbDescripcion.Text = filaSeleccionada.Cells["Descripcion"].Value.ToString();
                    tbPrecio.Text = filaSeleccionada.Cells["Precio"].Value.ToString();
                    cbProveedor.SelectedItem = filaSeleccionada.Cells["Proveedor"].Value.ToString();
                    lblPrecio.Visible = true;
                    tbPrecio.Visible = true;
                    cbProveedor.Visible = true;
                    lblProveedor.Visible = true;
                    CargarProveedores();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para modificar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCatProd.SelectedRows.Count > 0)
            {
                var confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar esta fila?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    var codigo = Convert.ToInt32(dgvCatProd.SelectedRows[0].Cells["Codigo"].Value);

                    string resultado;

                    if (mostrandoCategorias)
                    {
                        resultado = controladora.EliminarCategoria(codigo);
                        CargarCategorias();
                    }
                    else
                    {
                        resultado = controladora.EliminarProducto(codigo);
                        CargarProductos(categoriaSeleccionadaId);
                    }

                    MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Guardar (Agregar y Modificar)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                string resultado;

                if (mostrandoCategorias)
                {
                    var categoria = new Categoria
                    {
                        Nombre = tbNombre.Text,
                        Descripcion = tbDescripcion.Text
                    };

                    if (lblAgrMod.Text == "Agregar")
                    {
                        resultado = controladora.AgregarCategoria(categoria);
                    }
                    else
                    {
                        categoria.Codigo = Convert.ToInt32(dgvCatProd.SelectedRows[0].Cells["Codigo"].Value);
                        resultado = controladora.ModificarCategoria(categoria);
                    }

                    MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCategorias();
                }
                else
                {
                    var producto = new Producto
                    {
                        Nombre = tbNombre.Text,
                        Descripcion = tbDescripcion.Text,
                        Precio = decimal.Parse(tbPrecio.Text)
                    };

                    int proveedorId = Convert.ToInt32(cbProveedor.SelectedValue);

                    if (lblAgrMod.Text == "Agregar")
                    {
                        resultado = controladora.AgregarProducto(producto, categoriaSeleccionadaId, proveedorId);
                    }
                    else
                    {
                        producto.Codigo = Convert.ToInt32(dgvCatProd.SelectedRows[0].Cells["Codigo"].Value);
                        resultado = controladora.ModificarProducto(producto, categoriaSeleccionadaId, proveedorId);
                    }

                    MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos(categoriaSeleccionadaId);
                }

                LimpiarFormulario();
                gbCompletar.Enabled = false;
                lblAgrMod.Visible = false;
                gbAcciones.Enabled = true;
            }
        }

        //Boton Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
            gbAcciones.Enabled = true;
        }

        //Boton Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbBuscar.Text))
            {
                MessageBox.Show("Ingrese un nombre para buscar.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var regexNombre = new Regex(@"^[a-zA-Z0-9\s]+$");

            if (!regexNombre.IsMatch(tbBuscar.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido (letras, números y espacios).", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (mostrandoCategorias)
            {
                foreach (DataGridViewRow row in dgvCatProd.Rows)
                {
                    if (row.Cells["Nombre"]?.Value != null)
                    {
                        if (row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscar.Text.ToLower()))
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
            else
            {
                foreach (DataGridViewRow row in dgvCatProd.Rows)
                {
                    if (row.Cells["Nombre"]?.Value != null)
                    {
                        if (row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscar.Text.ToLower()))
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
        }

        //Boton Volver Menu Principal
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }

        //Boton Entrar Categoria
        private void btnEntrarCat_Click(object sender, EventArgs e)
        {
            if (dgvCatProd.CurrentRow != null && mostrandoCategorias)
            {
                categoriaSeleccionadaId = Convert.ToInt32(dgvCatProd.CurrentRow.Cells["Codigo"].Value);
                CargarProductos(categoriaSeleccionadaId);
                tbBuscar.Clear();
            }
        }

        //Boton Volver a Categorias
        private void btnVolverCat_Click(object sender, EventArgs e)
        {
            if (!mostrandoCategorias)
            {
                categoriaSeleccionadaId = -1;
                CargarCategorias();
                tbBuscar.Clear();
            }
        }

        private bool ValidarCampos()
        {
            var regexNombreDescripcion = new Regex(@"^[a-zA-Z0-9\s]+$");
            var regexPrecio = new Regex(@"^\d+(\.\d{1,2})?$");

            if (!regexNombreDescripcion.IsMatch(tbNombre.Text))
            {
                MessageBox.Show("El nombre debe contener solo letras, números y espacios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!regexNombreDescripcion.IsMatch(tbDescripcion.Text))
            {
                MessageBox.Show("La descripción debe contener solo letras, números y espacios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!mostrandoCategorias && cbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un proveedor válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!mostrandoCategorias && !regexPrecio.IsMatch(tbPrecio.Text))
            {
                MessageBox.Show("El precio debe ser un número con hasta 2 decimales.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            tbNombre.Clear();
            tbDescripcion.Clear();
            tbPrecio.Clear();
            if (cbProveedor.Visible)
            {
                cbProveedor.SelectedIndex = -1;
            }
            lblAgrMod.Text = string.Empty;
        }
    }
}