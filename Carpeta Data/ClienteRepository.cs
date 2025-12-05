using System.Collections.Generic;
using System.Data.SqlClient;
using Final_Inventario.Modelos;

namespace Final_Inventario.Data
{
    public class ClienteRepository : IRepositorio<Cliente>
    {
        public List<Cliente> GetAll()
        {
            var clientes = new List<Cliente>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM ClientesNuevos", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
            return clientes;
        }

        public Cliente GetById(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM ClientesNuevos WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Cliente
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Email = reader["Email"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    };
                }
            }
            return null;
        }

        public void Add(Cliente c)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"INSERT INTO ClientesNuevos (Nombre, Email, Telefono)
                                           VALUES (@Nombre, @Email, @Telefono)", conn);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Cliente c)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"UPDATE ClientesNuevos SET 
                                           Nombre = @Nombre, 
                                           Email = @Email, 
                                           Telefono = @Telefono 
                                           WHERE Id = @Id", conn);

                cmd.Parameters.AddWithValue("@Id", c.Id);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM ClientesNuevos WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
