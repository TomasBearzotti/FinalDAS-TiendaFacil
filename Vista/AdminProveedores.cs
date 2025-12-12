using Controladora;
using Modelo;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Vista
{
    public partial class AdminProveedores : Form
    {
        public AdminProveedores()
        {
            InitializeComponent();
            CargarProveedores();
            lblAgrMod.Visible = false;
            gbCompletar.Enabled = false;
        }

        private void CargarProveedores()
        {
            dgvProveedores.DataSource = null;

            var proveedores = Controladora.ABM.Instancia.ListarProveedores();

            var proveedoresConCUIT = proveedores.Select(p => new
            {
                p.Codigo,
                p.Nombre,
                p.CUIT,
                p.Direccion,
                p.Contacto
            }).ToList();

            dgvProveedores.DataSource = proveedoresConCUIT;

            dgvProveedores.Columns["Codigo"].HeaderText = "Código";
            dgvProveedores.Columns["Nombre"].HeaderText = "Nombre";
            dgvProveedores.Columns["CUIT"].HeaderText = "CUIT";
            dgvProveedores.Columns["Direccion"].HeaderText = "Dirección";
            dgvProveedores.Columns["Contacto"].HeaderText = "Contacto";
        }

        private void CargarDatosProveedor(Modelo.Proveedor proveedor)
        {
            tbNombre.Text = proveedor.Nombre;
            tbCUIT.Text = proveedor.CUIT;
            tbDireccion.Text = proveedor.Direccion;
            tbContacto.Text = proveedor.Contacto;
        }

        // Boton Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblAgrMod.Text = "Agregar";
            lblAgrMod.Visible = true;
            gbCompletar.Enabled = true;
        }

        // Boton Modificar
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                var cuitSeleccionado = dgvProveedores.SelectedRows[0].Cells["CUIT"].Value.ToString();
                var proveedorSeleccionado = Controladora.ABM.Instancia.ListarProveedores()
                    .FirstOrDefault(p => p.CUIT == cuitSeleccionado);

                if (proveedorSeleccionado != null)
                {
                    CargarDatosProveedor(proveedorSeleccionado);

                    lblAgrMod.Text = "Modificar";
                    lblAgrMod.Visible = true;
                    gbCompletar.Enabled = true;
                    gbAcciones.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Proveedor no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para modificar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Boton Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                var cuitSeleccionado = dgvProveedores.SelectedRows[0].Cells["CUIT"].Value.ToString();
                var proveedorSeleccionado = Controladora.ABM.Instancia.ListarProveedores()
                    .FirstOrDefault(p => p.CUIT == cuitSeleccionado);

                if (proveedorSeleccionado != null)
                {
                    var confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar este proveedor?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmacion == DialogResult.Yes)
                    {
                        var resultado = Controladora.ABM.Instancia.EliminarProveedor(proveedorSeleccionado.Codigo);
                        MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarProveedores();
                    }
                }
                else
                {
                    MessageBox.Show("Error: No se encontró el proveedor para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Botón Guardar (Agregar o Modificar)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var nuevoProveedor = new Modelo.Proveedor
                {
                    Nombre = tbNombre.Text,
                    CUIT = tbCUIT.Text,
                    Direccion = tbDireccion.Text,
                    Contacto = tbContacto.Text
                };

                string resultado;

                // Agregar
                if (lblAgrMod.Text == "Agregar")
                {
                    resultado = Controladora.ABM.Instancia.AgregarProveedor(nuevoProveedor);
                }
                else //Modificar
                {
                    var cuitSeleccionado = dgvProveedores.SelectedRows[0].Cells["CUIT"].Value.ToString();
                    var proveedorSeleccionado = Controladora.ABM.Instancia.ListarProveedores()
                        .FirstOrDefault(p => p.CUIT == cuitSeleccionado);

                    if (proveedorSeleccionado != null)
                    {
                        nuevoProveedor.Codigo = proveedorSeleccionado.Codigo;
                        resultado = Controladora.ABM.Instancia.ModificarProveedor(nuevoProveedor);
                    }
                    else
                    {
                        resultado = "Error: No se encontró el proveedor para modificar.";
                    }
                }

                MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarProveedores();
                LimpiarFormulario();
                gbCompletar.Enabled = false;
                lblAgrMod.Visible = false;
                gbAcciones.Enabled = true;
            }
        }

        // Botón Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            gbCompletar.Enabled = false;
            lblAgrMod.Visible = false;
            gbAcciones.Enabled = true;
        }


        // Boton Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var regexCUIT = new Regex(@"^\d{2}-\d{8}-\d{1}$");

            if (!string.IsNullOrWhiteSpace(tbBuscar.Text))
            {
                if (regexCUIT.IsMatch(tbBuscar.Text))
                {
                    foreach (DataGridViewRow row in dgvProveedores.Rows)
                    {
                        bool coincide = false;

                        if (row.Cells["CUIT"].Value != null &&
                            row.Cells["CUIT"].Value.ToString().Contains(tbBuscar.Text))
                        {
                            coincide = true;
                        }
                        row.Selected = coincide;
                    }
                }
                else
                {
                    MessageBox.Show("Por favor ingrese un CUIT válido (formato 20-12345678-9).", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvProveedores.Rows)
                {
                    row.Selected = false;
                }
            }
        }

        //Boton Volver
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }


        // Validacion Campos
        private bool ValidarCampos()
        {
            var regexNombre = new Regex(@"^[a-zA-Z\s]+$");
            var regexCUIT = new Regex(@"^\d{2}-\d{8}-\d{1}$");
            var regexDireccion = new Regex(@"^[a-zA-Z0-9\s]+$");
            var regexContacto = new Regex(@"^(\d{10}|\w+@\w+\.\w+)$");

            if (!regexNombre.IsMatch(tbNombre.Text))
            {
                MessageBox.Show("El nombre debe contener solo letras y espacios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!regexCUIT.IsMatch(tbCUIT.Text))
            {
                MessageBox.Show("El CUIT debe tener el formato 30-12345678-2.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!regexDireccion.IsMatch(tbDireccion.Text))
            {
                MessageBox.Show("La dirección solo puede contener letras, números y espacios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!regexContacto.IsMatch(tbContacto.Text))
            {
                MessageBox.Show("El contacto debe ser un número de teléfono (10 dígitos) o un correo electrónico válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LimpiarFormulario()
        {
            tbNombre.Clear();
            tbCUIT.Clear();
            tbDireccion.Clear();
            tbContacto.Clear();
            lblAgrMod.Text = string.Empty;
        }
    }
}