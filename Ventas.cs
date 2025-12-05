using System;
using System.Windows.Forms;
using Final_Inventario.Data;
using Final_Inventario.Modelos;
using Final_Inventario.Negocio;

namespace Final_Inventario
{
    public partial class Ventas : Form
    {
        // Usa la interfaz en lugar de la clase directamente
        private readonly IRepositorio<Venta> repo = new VentaRepository();
        private readonly EventoVentas eventos = new EventoVentas();

        public Ventas()
        {
            InitializeComponent();
            eventos.VentaRegistrada += venta =>
            {
                // Refrescar grilla y notificar
                dgvVentas.DataSource = repo.GetAll();
                MessageBox.Show($"Venta registrada: Cliente {venta.ClienteId}, Producto {venta.ProductoId}, Total {venta.Total}");
            };
            dgvVentas.DataSource = repo.GetAll();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var venta = new Venta
                {
                    Fecha = dtpFecha.Value,
                    ClienteId = int.Parse(txtClienteId.Text),
                    ProductoId = int.Parse(txtProductoId.Text),
                    Cantidad = int.Parse(txtCantidad.Text),
                    Total = decimal.Parse(txtTotal.Text)
                };

                repo.Add(venta); // ahora sí reconoce Add()
                eventos.OnVentaRegistrada(venta);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
