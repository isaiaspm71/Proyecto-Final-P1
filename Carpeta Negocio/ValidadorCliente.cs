using System;
using System.Text.RegularExpressions;
using Final_Inventario.Modelos;

namespace Final_Inventario.Negocio
{
    public class ValidadorCliente : IValidador<Cliente>
    {
        public void Validar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(c.Email) || !Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Email inválido.");
            if (string.IsNullOrWhiteSpace(c.Telefono))
                throw new ArgumentException("El teléfono es obligatorio.");
        }
    }
}
