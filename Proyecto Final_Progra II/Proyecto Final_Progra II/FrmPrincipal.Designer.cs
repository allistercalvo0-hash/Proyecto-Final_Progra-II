
using static System.Net.Mime.MediaTypeNames;

namespace GestionProductosVentas
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnProductos = new Button();
            btnSalir = new Button();
            btnClientes = new Button();
            btnVentas = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitulo.Location = new Point(159, 49);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(700, 54);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE PRODUCTOS Y VENTAS";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblSubtitulo.Location = new Point(367, 136);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(245, 28);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Menú principal del sistema";
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(64, 64, 64);
            btnProductos.Font = new System.Drawing.Font("Segoe UI", 12F, FontStyle.Bold);
            btnProductos.Location = new Point(367, 218);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(240, 47);
            btnProductos.TabIndex = 2;
            btnProductos.Text = "GESTIONAR PRODUCTOS";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(192, 57, 43);
            btnSalir.Font = new System.Drawing.Font("Segoe UI", 11F);
            btnSalir.Location = new Point(367, 411);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(240, 45);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(64, 64, 64);
            btnClientes.Font = new System.Drawing.Font("Segoe UI", 11F);
            btnClientes.Location = new Point(367, 283);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(240, 45);
            btnClientes.TabIndex = 4;
            btnClientes.Text = "CLIENTES";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVentas
            // 
            btnVentas.BackColor = Color.FromArgb(64, 64, 64);
            btnVentas.Font = new System.Drawing.Font("Segoe UI", 11F);
            btnVentas.Location = new Point(367, 347);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(240, 45);
            btnVentas.TabIndex = 5;
            btnVentas.Text = "VENTAS";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Maroon;
            ClientSize = new Size(1007, 502);
            Controls.Add(btnVentas);
            Controls.Add(btnClientes);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnProductos);
            Controls.Add(btnSalir);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GestionProductosVentas";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnClientes;
        private Button btnVentas;
    }
}
