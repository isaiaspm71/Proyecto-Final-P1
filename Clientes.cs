using System;
using System.Linq;
using System.Windows.Forms;
using Final_Inventario.Data;
using Final_Inventario.Modelos;
using Final_Inventario.Negocio;

namespace Final_Inventario
{
    public partial class Clientes : Form
    {
        private readonly ClienteRepository repo = new ClienteRepository();
        private readonly ValidadorCliente validador = new ValidadorCliente();

        public Clientes()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar()
        {
            dgvClientes.DataSource = repo.GetAll();
        }

        private Cliente LeerFormulario()
        {
            return new Cliente
            {
                Nombre = txtNombre.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var c = LeerFormulario();
                validador.Validar(c);
                repo.Add(c);
                Cargar();
                MessageBox.Show("Cliente guardado.");
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            try
            {
                int id = (int)dgvClientes.CurrentRow.Cells["Id"].Value;
                var c = LeerFormulario(); c.Id = id;
                validador.Validar(c);
                repo.Update(c);
                Cargar();
                MessageBox.Show("Cliente actualizado.");
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            try
            {
                int id = (int)dgvClientes.CurrentRow.Cells["Id"].Value;
                repo.Delete(id);
                Cargar();
                MessageBox.Show("Cliente eliminado.");
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var crit = txtBuscar.Text.Trim().ToLower();
            var datos = repo.GetAll();
            var filtrado = datos.Where(c =>
                (c.Nombre ?? "").ToLower().Contains(crit) ||
                (c.Email ?? "").ToLower().Contains(crit) ||
                (c.Telefono ?? "").ToLower().Contains(crit)).ToList();
            dgvClientes.DataSource = filtrado;
        }
    }
}
