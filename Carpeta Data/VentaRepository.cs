using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Final_Inventario.Modelos;

namespace Final_Inventario.Data
{
    public class VentaRepository : IRepositorio<Venta>
    {
        public List<Venta> GetAll()
        {
            var ventas = new List<Venta>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM VentasNuevas", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ventas.Add(new Venta
                    {
                        Id = (int)reader["Id"],
                        Fecha = (DateTime)reader["Fecha"],
                        ClienteId = (int)reader["ClienteId"],
                        ProductoId = (int)reader["ProductoId"],
                        Cantidad = (int)reader["Cantidad"],
                        Total = (decimal)reader["Total"]
                    });
                }
            }
            return ventas;
        }

        public Venta GetById(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM VentasNuevas WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Venta
                    {
                        Id = (int)reader["Id"],
                        Fecha = (DateTime)reader["Fecha"],
                        ClienteId = (int)reader["ClienteId"],
                        ProductoId = (int)reader["ProductoId"],
                        Cantidad = (int)reader["Cantidad"],
                        Total = (decimal)reader["Total"]
                    };
                }
            }
            return null;
        }

        public void Add(Venta v)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"INSERT INTO VentasNuevas
                    (Fecha, ClienteId, ProductoId, Cantidad, Total)
                    VALUES (@Fecha, @ClienteId, @ProductoId, @Cantidad, @Total)", conn);

                cmd.Parameters.AddWithValue("@Fecha", v.Fecha);
                cmd.Parameters.AddWithValue("@ClienteId", v.ClienteId);
                cmd.Parameters.AddWithValue("@ProductoId", v.ProductoId);
                cmd.Parameters.AddWithValue("@Cantidad", v.Cantidad);
                cmd.Parameters.AddWithValue("@Total", v.Total);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Venta v)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"UPDATE VentasNuevas SET
                    Fecha=@Fecha, ClienteId=@ClienteId, ProductoId=@ProductoId, Cantidad=@Cantidad, Total=@Total
                    WHERE Id=@Id", conn);

                cmd.Parameters.AddWithValue("@Id", v.Id);
                cmd.Parameters.AddWithValue("@Fecha", v.Fecha);
                cmd.Parameters.AddWithValue("@ClienteId", v.ClienteId);
                cmd.Parameters.AddWithValue("@ProductoId", v.ProductoId);
                cmd.Parameters.AddWithValue("@Cantidad", v.Cantidad);
                cmd.Parameters.AddWithValue("@Total", v.Total);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM VentasNuevas WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
