using System;
using Final_Inventario.Modelos;

namespace Final_Inventario.Negocio
{
    public class EventoVentas
    {
        public event Action<Venta> VentaRegistrada;

        public void OnVentaRegistrada(Venta venta)
        {
            VentaRegistrada?.Invoke(venta);
        }
    }
}
