using System;
using System.Windows.Forms;

namespace Final_Inventario
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            using (var f = new Form1()) f.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            using (var f = new Clientes()) f.ShowDialog();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            using (var f = new Ventas()) f.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            using (var f = new Reportes()) f.ShowDialog();
        }
    }
}
