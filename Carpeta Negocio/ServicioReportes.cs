using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Inventario.Modelos;

namespace Final_Inventario.Negocio
{
    public class ServicioReportes
    {
        public Task<string> ExportarProductosCsvAsync(List<Producto> productos, string rutaArchivo)
        {
            return Task.Run(() =>
            {
                var lineas = new List<string> { "Id;Nombre;Precio;Stock;Categoria;Modelo;Procesador" };
                var prods = productos.OrderBy(p => p.Nombre).ToList();
                foreach (var p in prods)
                {
                    lineas.Add($"{p.Id};{p.Nombre};{p.Precio};{p.Stock};{p.Categoria};{p.Modelo};{p.Procesador}");
                }
                File.WriteAllLines(rutaArchivo, lineas, Encoding.UTF8);
                return rutaArchivo;
            });
        }

        public List<Producto> FiltrarPorCategoria(List<Producto> productos, string categoria)
        {
            return productos
                .Where(p => (p.Categoria ?? "").ToLower().Contains((categoria ?? "").ToLower()))
                .OrderByDescending(p => p.Stock)
                .ToList();
        }
    }
}
