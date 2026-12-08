
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using GestionProductosVentas.Datos;
using GestionProductosVentas.Logica;

namespace Proyecto_Final_Progra_II.Presentacion
{
    public partial class FrmVentas : Form
    {
        private readonly ClienteDatos clienteDatos = new ClienteDatos();
        private readonly VentaServicio ventaServicio = new VentaServicio();

        private readonly List<DetalleVentaTemporal> detalles =
            new List<DetalleVentaTemporal>();

        private DataTable productos;

        public FrmVentas()
        {
            InitializeComponent();

            ConfigurarFormulario();
            CargarClientes();
            CargarProductos();

            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
        }

        private void ConfigurarFormulario()
        {
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 10000;
            nudCantidad.Value = 1;

            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.MultiSelect = false;
            dgvDetalle.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarClientes()
        {
            try
            {
                DataTable clientes = clienteDatos.Listar();

                cmbClientes.DataSource = clientes;
                cmbClientes.DisplayMember = "Nombre";
                cmbClientes.ValueMember = "IdCliente";
                cmbClientes.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar clientes: " + ex.Message);
            }
        }

        private void CargarProductos()
        {
            try
            {
                productos = ventaServicio.ObtenerProductosDisponibles();

                cmbProductos.DataSource = productos;
                cmbProductos.DisplayMember = "Nombre";
                cmbProductos.ValueMember = "IdProducto";
                cmbProductos.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar productos: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int idProducto = Convert.ToInt32(
                cmbProductos.SelectedValue);

            int cantidad = Convert.ToInt32(nudCantidad.Value);

            DataRow[] filas = productos.Select(
                "IdProducto = " + idProducto);

            if (filas.Length == 0)
                return;

            int stock = Convert.ToInt32(filas[0]["Stock"]);

            if (cantidad > stock)
            {
                MessageBox.Show("No hay suficiente inventario.");
                return;
            }

            DetalleVentaTemporal existente =
                detalles.Find(d => d.IdProducto == idProducto);

            if (existente != null)
            {
                if (existente.Cantidad + cantidad > stock)
                {
                    MessageBox.Show(
                        "La cantidad supera el stock disponible.");
                    return;
                }

                existente.Cantidad += cantidad;
            }
            else
            {
                detalles.Add(new DetalleVentaTemporal
                {
                    IdProducto = idProducto,
                    Cantidad = cantidad
                });
            }

            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("IdProducto", typeof(int));
            tabla.Columns.Add("Producto", typeof(string));
            tabla.Columns.Add("Cantidad", typeof(int));
            tabla.Columns.Add("Precio", typeof(decimal));
            tabla.Columns.Add("Subtotal", typeof(decimal));

            decimal total = 0;

            foreach (DetalleVentaTemporal detalle in detalles)
            {
                DataRow[] filas = productos.Select(
                    "IdProducto = " + detalle.IdProducto);

                if (filas.Length == 0)
                    continue;

                string nombre = filas[0]["Nombre"].ToString();

                decimal precio = Convert.ToDecimal(
                    filas[0]["Precio"]);

                decimal subtotal = precio * detalle.Cantidad;

                total += subtotal;

                tabla.Rows.Add(
                    detalle.IdProducto,
                    nombre,
                    detalle.Cantidad,
                    precio,
                    subtotal);
            }

            dgvDetalle.DataSource = tabla;

            lblTotal.Text = "Total: " +
                total.ToString("C2");
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int idProducto = Convert.ToInt32(
                dgvDetalle.CurrentRow.Cells["IdProducto"].Value);

            detalles.RemoveAll(
                d => d.IdProducto == idProducto);

            MostrarDetalle();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (detalles.Count == 0)
            {
                MessageBox.Show(
                    "Agregue al menos un producto.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea registrar esta venta?",
                "Confirmar venta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int idCliente = Convert.ToInt32(
                    cmbClientes.SelectedValue);

                int idVenta = ventaServicio.RegistrarVenta(
                    idCliente, detalles);

                MessageBox.Show(
                    "Venta registrada correctamente.\n" +
                    "Número de venta: " + idVenta,
                    "Venta exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar la venta:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            detalles.Clear();

            cmbClientes.SelectedIndex = -1;
            cmbProductos.SelectedIndex = -1;

            nudCantidad.Value = 1;

            MostrarDetalle();
        }
    }
}
