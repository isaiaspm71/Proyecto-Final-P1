namespace Final_Inventario
{
    partial class Clientes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNombre, txtEmail, txtTelefono, txtBuscar;
        private System.Windows.Forms.Button btnGuardar, btnEditar, btnEliminar, btnBuscar;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Label lblNombre, lblEmail, lblTelefono, lblBuscar;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            int x1 = 20, x2 = 130, y = 20, dy = 30;

            this.lblNombre.Text = "Nombre:"; this.lblNombre.Location = new System.Drawing.Point(x1, y);
            this.txtNombre.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblEmail.Text = "Email:"; this.lblEmail.Location = new System.Drawing.Point(x1, y);
            this.txtEmail.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblTelefono.Text = "Teléfono:"; this.lblTelefono.Location = new System.Drawing.Point(x1, y);
            this.txtTelefono.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblBuscar.Text = "Buscar:"; this.lblBuscar.Location = new System.Drawing.Point(x1, y);
            this.txtBuscar.Location = new System.Drawing.Point(x2, y);
            this.btnBuscar.Text = "Buscar"; this.btnBuscar.Location = new System.Drawing.Point(x2 + 210, y - 2);
            y += dy;

            this.btnGuardar.Text = "Guardar"; this.btnGuardar.Location = new System.Drawing.Point(380, 20);
            this.btnEditar.Text = "Editar"; this.btnEditar.Location = new System.Drawing.Point(380, 60);
            this.btnEliminar.Text = "Eliminar"; this.btnEliminar.Location = new System.Drawing.Point(380, 100);

            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.dgvClientes.Location = new System.Drawing.Point(20, y + 10);
            this.dgvClientes.Size = new System.Drawing.Size(760, 220);

            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblNombre, txtNombre, lblEmail, txtEmail, lblTelefono, txtTelefono,
                lblBuscar, txtBuscar, btnBuscar, btnGuardar, btnEditar, btnEliminar, dgvClientes
            });
            this.Name = "Clientes";
            this.Text = "Clientes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
