using System;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Inventario.Data;
using Final_Inventario.Modelos;
using Final_Inventario.Negocio;

namespace Final_Inventario
{
    public partial class Form1 : Form
    {
        private readonly ProductoRepository repo = new ProductoRepository();
        private readonly ValidadorProducto validador = new ValidadorProducto();

        public Form1()
        {
            InitializeComponent();
            Cargar();
        }

        // Carga asíncrona de productos
        private async void Cargar()
        {
            dgvProductos.DataSource = await repo.GetAllAsync();
        }

        private Producto LeerFormulario()
        {
            return new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                Precio = decimal.TryParse(txtPrecio.Text, out var pr) ? pr : 0,
                Stock = int.TryParse(txtStock.Text, out var st) ? st : 0,
                RAM = txtRAM.Text.Trim(),
                Almacenamiento = txtAlmacenamiento.Text.Trim(),
                Tarjeta = txtTarjeta.Text.Trim(),
                Categoria = txtCategoria.Text.Trim(),
                Procesador = txtProcesador.Text.Trim(),
                Modelo = txtModelo.Text.Trim()
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var p = LeerFormulario();
                validador.Validar(p);
                repo.Add(p);
                Cargar();
                MessageBox.Show("Producto guardado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            try
            {
                int id = (int)dgvProductos.CurrentRow.Cells["Id"].Value;
                var p = LeerFormulario();
                p.Id = id;
                validador.Validar(p);
                repo.Update(p);
                Cargar();
                MessageBox.Show("Producto actualizado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            try
            {
                int id = (int)dgvProductos.CurrentRow.Cells["Id"].Value;
                repo.Delete(id);
                Cargar();
                MessageBox.Show("Producto eliminado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            var criterio = txtBuscar.Text.Trim().ToLower();
            var datos = await repo.GetAllAsync();
            var filtrado = datos.Where(p =>
                (p.Nombre ?? "").ToLower().Contains(criterio) ||
                (p.Modelo ?? "").ToLower().Contains(criterio) ||
                (p.Procesador ?? "").ToLower().Contains(criterio) ||
                (p.Categoria ?? "").ToLower().Contains(criterio)).ToList();
            dgvProductos.DataSource = filtrado;
        }

        // Exportar productos a CSV
        private void btnExportar_Click(object sender, EventArgs e)
        {
            var productos = repo.GetAll();
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "productos.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Id,Nombre,Precio,Stock,RAM,Almacenamiento,Tarjeta,Categoria,Procesador,Modelo");

                    foreach (var p in productos)
                    {
                        sb.AppendLine($"{p.Id},{p.Nombre},{p.Precio},{p.Stock},{p.RAM},{p.Almacenamiento},{p.Tarjeta},{p.Categoria},{p.Procesador},{p.Modelo}");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Exportado a: {sfd.FileName}");
                }
            }
        }
    }
}

   