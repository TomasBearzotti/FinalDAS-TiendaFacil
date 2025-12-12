using Controladora;
using Modelo;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Vista
{
    public partial class GestionarStock : Form
    {
        private readonly ABM controladora = ABM.Instancia;
        private bool mostrandoCategorias = true; 
        private int categoriaSeleccionadaId = -1;

        public GestionarStock()
        {
            InitializeComponent();
            ConfigurarDGV();
            CargarCategorias();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
            gbAccionesProd.Enabled = false;
        }

        private void ConfigurarDGV()
        {
            dgvCatProdStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatProdStock.MultiSelect = false;
            dgvCatProdStock.AutoGenerateColumns = false;
        }

        private void CargarCategorias()
        {
            dgvCatProdStock.DataSource = null; 

            var categorias = controladora.ListarCategorias();

            dgvCatProdStock.Columns.Clear();
            dgvCatProdStock.Columns.Add("Codigo", "Código");
            dgvCatProdStock.Columns.Add("Nombre", "Nombre");
            dgvCatProdStock.Columns.Add("Descripcion", "Descripción");
            dgvCatProdStock.Columns.Add("TotalProductos", "Total Productos");

            foreach (var categoria in categorias)
            {
                int totalProductos = controladora.ListarProductos().Count(p => p.Categoria.Codigo == categoria.Codigo);
                dgvCatProdStock.Rows.Add(categoria.Codigo, categoria.Nombre, categoria.Descripcion, totalProductos);
            }

            mostrandoCategorias = true;
            lblAcciones.Text = "Acciones Categorías";
        }

        private void CargarProductos(int categoriaId)
        {
            dgvCatProdStock.DataSource = null;
            dgvCatProdStock.Columns.Clear();

            dgvCatProdStock.Columns.Add("Codigo", "Código");
            dgvCatProdStock.Columns.Add("Nombre", "Nombre");
            dgvCatProdStock.Columns.Add("Descripcion", "Descripción");
            dgvCatProdStock.Columns.Add("Stock", "Stock");

            var productos = controladora.ListarProductos()
                            .Where(p => p.Categoria.Codigo == categoriaId).ToList();

            foreach (var producto in productos)
            {
                dgvCatProdStock.Rows.Add(
                    producto.Codigo,
                    producto.Nombre,
                    producto.Descripcion,
                    producto.Stock
                );
            }

            mostrandoCategorias = false;
            lblAcciones.Text = "Acciones Productos";
        }

        //Boton Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dgvCatProdStock.SelectedRows.Count > 0)
            {
                lblAgrMod.Text = "Agregar Stock";
                lblAgrMod.Visible = true;
                gbCompletar.Enabled = true;
                gbAccionesProd.Enabled = false;
            }
            else
            {
                MessageBox.Show("Seleccione un producto para agregar stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Restar
        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (dgvCatProdStock.SelectedRows.Count > 0)
            {
                lblAgrMod.Text = "Restar Stock";
                lblAgrMod.Visible = true;
                gbCompletar.Enabled = true;
                gbAccionesProd.Enabled = false;
            }
            else
            {
                MessageBox.Show("Seleccione un producto para restar stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Modificar
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCatProdStock.SelectedRows.Count > 0)
            {
                lblAgrMod.Text = "Modificar Stock";
                lblAgrMod.Visible = true;
                gbCompletar.Enabled = true;
                gbAccionesProd.Enabled = false;
            }
            else
            {
                MessageBox.Show("Seleccione un producto para modificar el stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //Boton Guardar (Agregar y Modificar)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var codigoProducto = Convert.ToInt32(dgvCatProdStock.SelectedRows[0].Cells["Codigo"].Value);
                var cantidadStock = int.Parse(tbStock.Text);
                string resultado;

                if (lblAgrMod.Text == "Agregar Stock")
                {
                    resultado = controladora.ActualizarStock(codigoProducto, cantidadStock);
                }
                else if (lblAgrMod.Text == "Restar Stock")
                {
                    var producto = controladora.ListarProductos().FirstOrDefault(p => p.Codigo == codigoProducto);

                    if (producto != null && producto.Stock - cantidadStock >= 0)
                    {
                        resultado = controladora.ActualizarStock(codigoProducto, -cantidadStock);
                    }
                    else
                    {
                        MessageBox.Show("No se puede reducir el stock por debajo de 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (lblAgrMod.Text == "Modificar Stock")
                {
                    var producto = controladora.ListarProductos().FirstOrDefault(p => p.Codigo == codigoProducto);

                    if (producto != null)
                    {
                        var cantidadSobreescribir = cantidadStock - producto.Stock;
                        resultado = controladora.ActualizarStock(codigoProducto, cantidadSobreescribir);
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Operación desconocida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProductos(categoriaSeleccionadaId);

                LimpiarFormulario();
                gbCompletar.Enabled = false;
                lblAgrMod.Visible = false;
                gbAccionesProd.Enabled = true;
            }
        }

        //Boton Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
            gbAccionesProd.Enabled = true;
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

            foreach (DataGridViewRow row in dgvCatProdStock.Rows)
            {
                if (row.Cells["Nombre"]?.Value != null)
                {
                    if (row.Cells["Nombre"].Value.ToString().ToLower().Contains(tbBuscarCat.Text.ToLower()))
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

        //Boton Buscar Prod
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


            foreach (DataGridViewRow row in dgvCatProdStock.Rows)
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

        //Boton Entrar Cat
        private void btnEntrarCat_Click(object sender, EventArgs e)
        {
            if (dgvCatProdStock.CurrentRow != null && mostrandoCategorias)
            {
                categoriaSeleccionadaId = Convert.ToInt32(dgvCatProdStock.CurrentRow.Cells["Codigo"].Value);
                CargarProductos(categoriaSeleccionadaId);
                gbAccionesCat.Enabled = false;
                gbAccionesProd.Enabled = true;   
            }
        }

        //Boton Volver a Cat
        private void btnVolverCat_Click(object sender, EventArgs e)
        {
            if (!mostrandoCategorias)
            {
                categoriaSeleccionadaId = -1;
                CargarCategorias();
                gbAccionesCat.Enabled = true;
                gbAccionesProd.Enabled = false;
            }
        }

        //Boton Volver Menu Principal
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }

        private bool ValidarCampos()
        {
            var regexStock = new Regex(@"^\d+$");

            if (!regexStock.IsMatch(tbStock.Text))
            {
                MessageBox.Show("El stock debe ser un número entero positivo.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            tbStock.Clear();
            lblAgrMod.Text = string.Empty;
        }
    }
}