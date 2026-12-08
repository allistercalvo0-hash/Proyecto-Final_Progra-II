
using System;
using System.Data;
using System.Windows.Forms;
using GestionProductosVentas.Logica;

namespace GestionProductosVentas
{
    public partial class FrmProductos : Form
    {
        private readonly ProductoServicio servicio = new ProductoServicio();

        private int idProductoSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();

            btnGuardar.Click += btnGuardar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnBuscar.Click += btnBuscar_Click;
            dgvProductos.CellClick += dgvProductos_CellClick;

            CargarCategorias();
            CargarProductos();
        }

        private void CargarCategorias()
        {
            try
            {
                cboCategoria.DataSource = servicio.ListarCategorias();
                cboCategoria.DisplayMember = "Nombre";
                cboCategoria.ValueMember = "IdCategoria";
                cboCategoria.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource = servicio.ListarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private bool Validar()
        {
            errProvider.Clear();
            bool correcto = true;

            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                errProvider.SetError(txtCodigo, "Ingrese el código.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errProvider.SetError(txtNombre, "Ingrese el nombre.");
                correcto = false;
            }

            decimal precio;

            if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
            {
                errProvider.SetError(txtPrecio, "El precio debe ser mayor que cero.");
                correcto = false;
            }

            int stock;

            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                errProvider.SetError(txtStock, "Ingrese un stock válido.");
                correcto = false;
            }

            if (cboCategoria.SelectedIndex == -1)
            {
                errProvider.SetError(cboCategoria, "Seleccione una categoría.");
                correcto = false;
            }

            return correcto;
        }

        private Producto ObtenerProducto()
        {
            return new Producto
            {
                IdProducto = idProductoSeleccionado,
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Precio = decimal.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text),
                IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue)
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                Producto producto = ObtenerProducto();

                producto.IdProducto = 0;

                servicio.Registrar(producto);

                MessageBox.Show("Producto guardado correctamente.");

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un producto para modificar.");
                return;
            }

            if (!Validar()) return;

            try
            {
                Producto producto = ObtenerProducto();

                servicio.Modificar(producto);

                MessageBox.Show("Producto modificado correctamente.");

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                servicio.Eliminar(idProductoSeleccionado);

                MessageBox.Show("Producto eliminado correctamente.");

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource =
                    servicio.BuscarProductos(txtBuscar.Text.Trim());

                idProductoSeleccionado = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

            if (fila.Cells["IdProducto"].Value == null) return;

            idProductoSeleccionado =
                Convert.ToInt32(fila.Cells["IdProducto"].Value);

            txtCodigo.Text = Convert.ToString(fila.Cells["Codigo"].Value);
            txtNombre.Text = Convert.ToString(fila.Cells["Nombre"].Value);
            txtPrecio.Text = Convert.ToString(fila.Cells["Precio"].Value);
            txtStock.Text = Convert.ToString(fila.Cells["Stock"].Value);

            cboCategoria.SelectedValue =
                Convert.ToInt32(fila.Cells["IdCategoria"].Value);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idProductoSeleccionado = 0;

            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtBuscar.Clear();

            cboCategoria.SelectedIndex = -1;

            errProvider.Clear();

            txtCodigo.Focus();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
        }
    }
}
