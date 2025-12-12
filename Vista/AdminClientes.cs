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
    public partial class AdminClientes : Form
    {
        public AdminClientes()
        {
            InitializeComponent();
            CargarClientes();
            lblAgrMod.Visible = false;
            gbCompletar.Enabled = false;
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = null;

            var clientes = Controladora.ABM.Instancia.ListarClientes();

            var clientesConDNIoCUIT = clientes.Select(c => new
            {
                c.Codigo,
                c.Nombre,
                DNIoCUIT = c.DNI ?? c.CUIT,
                c.Direccion,
                c.Contacto
            }).ToList();


            dgvClientes.DataSource = clientesConDNIoCUIT;

            dgvClientes.Columns["Codigo"].HeaderText = "Código";
            dgvClientes.Columns["Nombre"].HeaderText = "Nombre";
            dgvClientes.Columns["DNIoCUIT"].HeaderText = "DNI/CUIT";
            dgvClientes.Columns["Direccion"].HeaderText = "Dirección";
            dgvClientes.Columns["Contacto"].HeaderText = "Contacto";
        }

        private void CargarDatosCliente(Modelo.Cliente cliente)
        {
            tbNombre.Text = cliente.Nombre;
            tbDNICUIT.Text = cliente.DNI ?? cliente.CUIT;
            tbDireccion.Text = cliente.Direccion;
            tbContacto.Text = cliente.Contacto;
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
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var dniOCuitSeleccionado = dgvClientes.SelectedRows[0].Cells["DNIoCUIT"].Value.ToString();
                var clienteSeleccionado = Controladora.ABM.Instancia.ListarClientes()
                    .FirstOrDefault(c => c.DNI == dniOCuitSeleccionado || c.CUIT == dniOCuitSeleccionado);

                if (clienteSeleccionado != null)
                {
                    CargarDatosCliente(clienteSeleccionado);

                    lblAgrMod.Text = "Modificar";
                    lblAgrMod.Visible = true;
                    gbCompletar.Enabled = true;
                    gbAcciones.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Cliente no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para modificar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Boton Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var dniOCuitSeleccionado = dgvClientes.SelectedRows[0].Cells["DNIoCUIT"].Value.ToString();
                var clienteSeleccionado = Controladora.ABM.Instancia.ListarClientes()
                    .FirstOrDefault(c => c.DNI == dniOCuitSeleccionado || c.CUIT == dniOCuitSeleccionado);

                if (clienteSeleccionado != null)
                {
                    var confirmacion = MessageBox.Show("¿Está seguro de que desea eliminar este cliente?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmacion == DialogResult.Yes)
                    {
                        var resultado = Controladora.ABM.Instancia.EliminarCliente(clienteSeleccionado.Codigo);
                        MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarClientes();
                    }
                }
                else
                {
                    MessageBox.Show("Error: No se encontró el cliente para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        // Boton Guardar (Agregar o Modificar)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var nuevoCliente = new Modelo.Cliente
                {
                    Nombre = tbNombre.Text,
                    DNI = tbDNICUIT.Text.Length == 8 ? tbDNICUIT.Text : null,
                    CUIT = tbDNICUIT.Text.Length > 8 ? tbDNICUIT.Text : null,
                    Direccion = tbDireccion.Text,
                    Contacto = tbContacto.Text
                };

                string resultado;

                if (lblAgrMod.Text == "Agregar") //Agregar
                {
                    resultado = Controladora.ABM.Instancia.AgregarCliente(nuevoCliente);
                }
                else //Modificar
                {

                    var dniOCuitSeleccionado = dgvClientes.SelectedRows[0].Cells["DNIoCUIT"].Value.ToString();
                    var clienteSeleccionado = Controladora.ABM.Instancia.ListarClientes()
                        .FirstOrDefault(c => c.DNI == dniOCuitSeleccionado || c.CUIT == dniOCuitSeleccionado);

                    if (clienteSeleccionado != null)
                    {
                        nuevoCliente.Codigo = clienteSeleccionado.Codigo;
                        resultado = Controladora.ABM.Instancia.ModificarCliente(nuevoCliente);
                    }
                    else
                    {
                        resultado = "Error: No se encontró el cliente para modificar.";
                    }
                }

                MessageBox.Show(resultado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarClientes();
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

        // Botón Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var regexDNI = new Regex(@"^\d{8}$");
            var regexCUIT = new Regex(@"^\d{2}-\d{8}-\d{1}$");
            
            if (!string.IsNullOrWhiteSpace(tbBuscar.Text))
            {
                if (regexDNI.IsMatch(tbBuscar.Text) || regexCUIT.IsMatch(tbBuscar.Text))
                {
                    foreach (DataGridViewRow row in dgvClientes.Rows)
                    {
                        bool coincide = false;

                        if (row.Cells["DNIoCUIT"].Value != null &&
                            row.Cells["DNIoCUIT"].Value.ToString().Contains(tbBuscar.Text))
                        {
                            coincide = true;
                        }
                        row.Selected = coincide;
                    }
                }
                else
                {
                    MessageBox.Show("Por favor ingrese un DNI o un CUIT válido.", "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvClientes.Rows)
                {
                    row.Selected = false;
                }
            }
        }

        // Boton Volver Menu Principal
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
        }

        private bool ValidarCampos()
        {
            var regexNombre = new Regex(@"^[a-zA-Z\s]+$");
            var regexDNI = new Regex(@"^\d{8}$");
            var regexCUIT = new Regex(@"^\d{2}-\d{8}-\d{1}$");
            var regexDireccion = new Regex(@"^[a-zA-Z0-9\s]+$");
            var regexContacto = new Regex(@"^(\d{10}|\w+@\w+\.\w+)$");

            if (!regexNombre.IsMatch(tbNombre.Text))
            {
                MessageBox.Show("El nombre debe contener solo letras y espacios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!regexDNI.IsMatch(tbDNICUIT.Text) && !regexCUIT.IsMatch(tbDNICUIT.Text))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos o el CUIT debe tener el formato 30-12345678-2.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            tbDNICUIT.Clear();
            tbDireccion.Clear();
            tbContacto.Clear();
            lblAgrMod.Text = string.Empty;
        }
    }
}
