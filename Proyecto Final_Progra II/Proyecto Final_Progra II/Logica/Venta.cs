using System;

namespace GestionProductosVentas.Logica
{
    public class Venta
    {
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }

        public DateTime FechaVenta { get; set; }

        public decimal Total { get; set; }

       
        public decimal CalcularTotal(decimal subtotal, decimal impuesto)
        {
            if (subtotal < 0)
                throw new InvalidOperationException(
                    "El subtotal no puede ser negativo.");

            if (impuesto < 0)
                throw new InvalidOperationException(
                    "El impuesto no puede ser negativo.");

            Total = subtotal + impuesto;

            return Total;
        }
    }
}