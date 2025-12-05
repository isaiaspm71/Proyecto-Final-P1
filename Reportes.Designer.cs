namespace Final_Inventario
{
    partial class Reportes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvProductos, dgvClientes, dgvVentas;
        private System.Windows.Forms.TextBox txtFiltroCategoria;
        private System.Windows.Forms.Button btnFiltrar, btnRefrescar;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.txtFiltroCategoria = new System.Windows.Forms.TextBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();

            this.dgvProductos.Location = new System.Drawing.Point(20, 20);
            this.dgvProductos.Size = new System.Drawing.Size(760, 130);

            this.dgvClientes.Location = new System.Drawing.Point(20, 160);
            this.dgvClientes.Size = new System.Drawing.Size(760, 130);

            this.dgvVentas.Location = new System.Drawing.Point(20, 300);
            this.dgvVentas.Size = new System.Drawing.Size(760, 130);

            this.txtFiltroCategoria.Location = new System.Drawing.Point(20, 440);
            this.txtFiltroCategoria.Size = new System.Drawing.Size(200, 22);

            this.btnFiltrar.Text = "Filtrar por categoría";
            this.btnFiltrar.Location = new System.Drawing.Point(230, 438);
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);

            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.Location = new System.Drawing.Point(380, 438);
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);

            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                dgvProductos, dgvClientes, dgvVentas, txtFiltroCategoria, btnFiltrar, btnRefrescar
            });
            this.Name = "Reportes";
            this.Text = "Reportes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
