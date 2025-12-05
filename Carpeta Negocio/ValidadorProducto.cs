using System;
using Final_Inventario.Modelos;

namespace Final_Inventario.Negocio
{
    public class ValidadorProducto : IValidador<Producto>
    {
        public void Validar(Producto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (p.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.");
            if (p.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }
    }
}
