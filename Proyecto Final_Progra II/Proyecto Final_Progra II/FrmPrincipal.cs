
using Proyecto_Final_Progra_II.Presentacion;
using System;
using System.Windows.Forms;

namespace GestionProductosVentas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmProductos formulario = new FrmProductos();
            formulario.ShowDialog();
        }


        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmClientes frmClientes = new FrmClientes();
            frmClientes.ShowDialog();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ENTRÓ AL EVENTO DE VENTAS");

            FrmVentas formulario = new FrmVentas();
            formulario.ShowDialog();
        }
    }

}

