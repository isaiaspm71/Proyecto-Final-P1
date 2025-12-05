using System;
using System.Windows.Forms;
using Final_Inventario.Data;
using Final_Inventario.Modelos;
using System.Collections.Generic;
using Final_Inventario.Negocio;

namespace Final_Inventario
{
    public partial class Reportes : Form
    {
        private readonly ProductoRepository productosRepo = new ProductoRepository();
        private readonly ClienteRepository clientesRepo = new ClienteRepository();
        private readonly VentaRepository ventasRepo = new VentaRepository();
        private readonly ServicioReportes servicio = new ServicioReportes();

        public Reportes()
        {
            InitializeComponent();
            CargarTodo();
        }

        private void CargarTodo()
        {
            dgvProductos.DataSource = productosRepo.GetAll();
            dgvClientes.DataSource = clientesRepo.GetAll();
            dgvVentas.DataSource = ventasRepo.GetAll();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            var categoria = txtFiltroCategoria.Text;
            var filtrados = servicio.FiltrarPorCategoria(productosRepo.GetAll(), categoria);
            dgvProductos.DataSource = filtrados;
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarTodo();
        }
    }
}
