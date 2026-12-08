
namespace GestionProductosVentas.Logica
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }

        public decimal ValorInventario
        {
            get { return Precio * Stock; }
        }

        public string EstadoStock
        {
            get
            {
                return Stock == 0 ? "Agotado" :
                       Stock <= 5 ? "Bajo" : "Disponible";
            }
        }
    }
}
