namespace GestionProductosVentas.Logica
{
    public class Persona
    {
        private string cedula;
        private string nombre;
        private string telefono;

        public string Cedula { get => cedula; set => cedula = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Telefono { get => telefono; set => telefono = value; }

        public Persona() { }

        public Persona(string cedula, string nombre, string telefono)
        {
            this.cedula = cedula;
            this.nombre = nombre;
            this.telefono = telefono;
        }
    }
}