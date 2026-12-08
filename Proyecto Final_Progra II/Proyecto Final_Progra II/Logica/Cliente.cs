namespace GestionProductosVentas.Logica
{
    public class Cliente : Persona
    {
        public int IdCliente { get; set; }
        public string Correo { get; set; }

        public Cliente() { }

        public Cliente(int idCliente, string cedula, string nombre, string telefono, string correo)
            : base(cedula, nombre, telefono)
        {
            IdCliente = idCliente;
            Correo = correo;
        }
    }
}