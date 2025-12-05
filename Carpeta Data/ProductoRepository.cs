using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Final_Inventario.Modelos;

namespace Final_Inventario.Data
{
    public class ProductoRepository : IRepositorio<Producto>
    {
        public List<Producto> GetAll()
        {
            var productos = new List<Producto>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM ProductosNuevos", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    productos.Add(new Producto
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Precio = (decimal)reader["Precio"],
                        Stock = (int)reader["Stock"],
                        RAM = reader["RAM"] as string,
                        Almacenamiento = reader["Almacenamiento"] as string,
                        Tarjeta = reader["Tarjeta"] as string,
                        Categoria = reader["Categoria"] as string,
                        Procesador = reader["Procesador"] as string,
                        Modelo = reader["Modelo"] as string
                    });
                }
            }
            return productos;
        }

        public Producto GetById(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM ProductosNuevos WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Producto
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Precio = (decimal)reader["Precio"],
                        Stock = (int)reader["Stock"],
                        RAM = reader["RAM"] as string,
                        Almacenamiento = reader["Almacenamiento"] as string,
                        Tarjeta = reader["Tarjeta"] as string,
                        Categoria = reader["Categoria"] as string,
                        Procesador = reader["Procesador"] as string,
                        Modelo = reader["Modelo"] as string
                    };
                }
            }
            return null;
        }

        public void Add(Producto p)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"INSERT INTO ProductosNuevos
                    (Nombre, Precio, Stock, RAM, Almacenamiento, Tarjeta, Categoria, Procesador, Modelo)
                    VALUES (@Nombre, @Precio, @Stock, @RAM, @Almacenamiento, @Tarjeta, @Categoria, @Procesador, @Modelo)", conn);

                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@RAM", (object)p.RAM ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Almacenamiento", (object)p.Almacenamiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tarjeta", (object)p.Tarjeta ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Categoria", (object)p.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Procesador", (object)p.Procesador ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object)p.Modelo ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Producto p)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"UPDATE ProductosNuevos SET
                    Nombre=@Nombre, Precio=@Precio, Stock=@Stock,
                    RAM=@RAM, Almacenamiento=@Almacenamiento, Tarjeta=@Tarjeta,
                    Categoria=@Categoria, Procesador=@Procesador, Modelo=@Modelo
                    WHERE Id=@Id", conn);

                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@RAM", (object)p.RAM ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Almacenamiento", (object)p.Almacenamiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tarjeta", (object)p.Tarjeta ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Categoria", (object)p.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Procesador", (object)p.Procesador ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Modelo", (object)p.Modelo ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM ProductosNuevos WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public async Task<List<Producto>> GetAllAsync()
        {
            var productos = new List<Producto>();
            using (var conn = Db.GetConnection())
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT * FROM ProductosNuevos", conn);
                var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    productos.Add(new Producto
                    {
                        Id = (int)reader["Id"],
                        Nombre = (string)reader["Nombre"],
                        Precio = (decimal)reader["Precio"],
                        Stock = (int)reader["Stock"],
                        RAM = (string)reader["RAM"],
                        Almacenamiento = (string)reader["Almacenamiento"],
                        Tarjeta = (string)reader["Tarjeta"],
                        Categoria = (string)reader["Categoria"],
                        Procesador = (string)reader["Procesador"],
                        Modelo = (string)reader["Modelo"]
                    });
                }
            }
            return productos;
        }

    }
}
