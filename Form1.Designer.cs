namespace Final_Inventario
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtRAM;
        private System.Windows.Forms.TextBox txtAlmacenamiento;
        private System.Windows.Forms.TextBox txtTarjeta;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.TextBox txtProcesador;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Label lblNombre, lblPrecio, lblStock, lblRAM, lblAlmacenamiento, lblTarjeta, lblCategoria, lblProcesador, lblModelo, lblBuscar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtRAM = new System.Windows.Forms.TextBox();
            this.txtAlmacenamiento = new System.Windows.Forms.TextBox();
            this.txtTarjeta = new System.Windows.Forms.TextBox();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.txtProcesador = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblRAM = new System.Windows.Forms.Label();
            this.lblAlmacenamiento = new System.Windows.Forms.Label();
            this.lblTarjeta = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblProcesador = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            int x1 = 20, x2 = 130, y = 20, dy = 30;

            this.lblNombre.Text = "Nombre:"; this.lblNombre.Location = new System.Drawing.Point(x1, y);
            this.txtNombre.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblPrecio.Text = "Precio:"; this.lblPrecio.Location = new System.Drawing.Point(x1, y);
            this.txtPrecio.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblStock.Text = "Stock:"; this.lblStock.Location = new System.Drawing.Point(x1, y);
            this.txtStock.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblRAM.Text = "RAM:"; this.lblRAM.Location = new System.Drawing.Point(x1, y);
            this.txtRAM.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblAlmacenamiento.Text = "Almacenamiento:"; this.lblAlmacenamiento.Location = new System.Drawing.Point(x1, y);
            this.txtAlmacenamiento.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblTarjeta.Text = "Tarjeta:"; this.lblTarjeta.Location = new System.Drawing.Point(x1, y);
            this.txtTarjeta.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblCategoria.Text = "Categoría:"; this.lblCategoria.Location = new System.Drawing.Point(x1, y);
            this.txtCategoria.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblProcesador.Text = "Procesador:"; this.lblProcesador.Location = new System.Drawing.Point(x1, y);
            this.txtProcesador.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblModelo.Text = "Modelo:"; this.lblModelo.Location = new System.Drawing.Point(x1, y);
            this.txtModelo.Location = new System.Drawing.Point(x2, y); y += dy;

            this.lblBuscar.Text = "Buscar:"; this.lblBuscar.Location = new System.Drawing.Point(x1, y);
            this.txtBuscar.Location = new System.Drawing.Point(x2, y);
            this.btnBuscar.Text = "Buscar"; this.btnBuscar.Location = new System.Drawing.Point(x2 + 210, y - 2);
            y += dy;

            this.btnGuardar.Text = "Guardar"; this.btnGuardar.Location = new System.Drawing.Point(400, 20);
            this.btnEditar.Text = "Editar"; this.btnEditar.Location = new System.Drawing.Point(400, 60);
            this.btnEliminar.Text = "Eliminar"; this.btnEliminar.Location = new System.Drawing.Point(400, 100);
            this.btnExportar.Text = "Exportar CSV"; this.btnExportar.Location = new System.Drawing.Point(400, 140);

            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            this.dgvProductos.Location = new System.Drawing.Point(20, y + 10);
            this.dgvProductos.Size = new System.Drawing.Size(760, 220);

            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblNombre, txtNombre, lblPrecio, txtPrecio, lblStock, txtStock,
                lblRAM, txtRAM, lblAlmacenamiento, txtAlmacenamiento, lblTarjeta, txtTarjeta,
                lblCategoria, txtCategoria, lblProcesador, txtProcesador, lblModelo, txtModelo,
                lblBuscar, txtBuscar, btnBuscar, btnGuardar, btnEditar, btnEliminar, btnExportar,
                dgvProductos
            });
            this.Name = "Form1";
            this.Text = "Productos";

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
