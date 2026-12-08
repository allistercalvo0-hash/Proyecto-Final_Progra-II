using GestionProductosVentas.Logica;
using System;
using System.Linq;
using System.Windows.Forms;


namespace Proyecto_Final_Progra_II.Presentacion
{
    public partial class FrmClientes : Form
    {
        private ClienteServicio clienteServicio = new ClienteServicio();
        private int idClienteSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = clienteServicio.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la información: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtBuscar.Clear();
            epValidacion.Clear();
            idClienteSeleccionado = 0;
            txtCedula.Focus();
        }

        private bool ValidarCampos()
        {
            bool esValido = true;
            epValidacion.Clear();

            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                epValidacion.SetError(txtCedula, "La cédula es obligatoria.");
                esValido = false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                epValidacion.SetError(txtNombre, "El nombre es obligatorio.");
                esValido = false;
            }
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text) &&
                !txtTelefono.Text.All(c => char.IsDigit(c) || c == '-'))
            {
                epValidacion.SetError(txtTelefono, "El teléfono solo puede tener números.");
                esValido = false;
            }
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) && !txtCorreo.Text.Contains("@"))
            {
                epValidacion.SetError(txtCorreo, "El correo no tiene un formato válido.");
                esValido = false;
            }
            return esValido;
        }

        private Cliente ObtenerClienteDelFormulario()
        {
            return new Cliente(idClienteSeleccionado, txtCedula.Text.Trim(), txtNombre.Text.Trim(),
                               txtTelefono.Text.Trim(), txtCorreo.Text.Trim());
        }

        // ---------- Eventos ----------
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                if (clienteServicio.Guardar(ObtenerClienteDelFormulario()))
                {
                    MessageBox.Show("Cliente guardado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarCampos()) return;
            try
            {
                if (clienteServicio.Modificar(ObtenerClienteDelFormulario()))
                {
                    MessageBox.Show("Cliente modificado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la tabla.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult respuesta = MessageBox.Show("¿Desea eliminar este cliente?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                if (clienteServicio.Eliminar(idClienteSeleccionado))
                {
                    MessageBox.Show("Cliente eliminado.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarClientes();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar (puede tener ventas asociadas): " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvClientes.DataSource = clienteServicio.Buscar(txtBuscar.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            CargarClientes();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idClienteSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);
            txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
        }
    }
}