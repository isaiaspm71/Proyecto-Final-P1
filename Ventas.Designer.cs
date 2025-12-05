namespace Final_Inventario
{
    partial class Ventas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtClienteId, txtProductoId, txtCantidad, txtTotal;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Label lblFecha, lblClienteId, lblProductoId, lblCantidad, lblTotal;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtClienteId = new System.Windows.Forms.TextBox();
            this.txtProductoId = new System.Windows.Forms.TextBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblClienteId = new System.Windows.Forms.Label();
            this.lblProductoId = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();

            int x1 = 20, x2 = 150, y = 20, dy = 35;

            this.lblFecha.Text = "Fecha:"; this.lblFecha.Location = new System.Drawing.Point(x1, y - 20);
            this.dtpFecha.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblClienteId.Text = "ID Cliente:"; this.lblClienteId.Location = new System.Drawing.Point(x1, y - 20);
            this.txtClienteId.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblProductoId.Text = "ID Producto:"; this.lblProductoId.Location = new System.Drawing.Point(x1, y - 20);
            this.txtProductoId.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblCantidad.Text = "Cantidad:"; this.lblCantidad.Location = new System.Drawing.Point(x1, y - 20);
            this.txtCantidad.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblTotal.Text = "Total:"; this.lblTotal.Location = new System.Drawing.Point(x1, y - 20);
            this.txtTotal.Location = new System.Drawing.Point(x2, y); y += dy;

            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Location = new System.Drawing.Point(x2, y);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.dgvVentas.Location = new System.Drawing.Point(20, y + 50);
            this.dgvVentas.Size = new System.Drawing.Size(760, 240);

            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblFecha, dtpFecha, lblClienteId, txtClienteId, lblProductoId, txtProductoId,
                lblCantidad, txtCantidad, lblTotal, txtTotal, btnRegistrar, dgvVentas
            });
            this.Name = "Ventas";
            this.Text = "Registro de Ventas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
