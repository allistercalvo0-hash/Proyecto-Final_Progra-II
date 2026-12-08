using GestionProductosVentas.Datos; 
using System.Data;

namespace GestionProductosVentas.Logica
{
    public class ClienteServicio
    {
        private ClienteDatos clienteDatos = new ClienteDatos();

        public bool Guardar(Cliente cliente)
        {
            if (clienteDatos.ExisteCedula(cliente.Cedula))
                throw new Exception("Ya existe un cliente con esa cédula.");
            return clienteDatos.Insertar(cliente);
        }

        public bool Modificar(Cliente cliente)
        {
            if (clienteDatos.ExisteCedula(cliente.Cedula, cliente.IdCliente))
                throw new Exception("Ya existe otro cliente con esa cédula.");
            return clienteDatos.Modificar(cliente);
        }

        public bool Eliminar(int idCliente) => clienteDatos.Eliminar(idCliente);
        public DataTable Buscar(string texto) => clienteDatos.Buscar(texto);
        public DataTable Listar() => clienteDatos.Listar();
    }
}