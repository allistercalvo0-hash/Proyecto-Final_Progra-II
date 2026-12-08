using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using GestionProductosVentas.Logica;

namespace GestionProductosVentas.Datos
{
    public class ClienteDatos
    {
        private Conexion conexionBD = new Conexion();

        private void AbrirSiEstaCerrada(SqlConnection conexion)
        {
            if (conexion.State != ConnectionState.Open)
            {
                conexion.Open();
            }
        }

        public bool Insertar(Cliente cliente)
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "INSERT INTO Clientes (Cedula, Nombre, Telefono, Correo) " +
                                  "VALUES (@cedula, @nombre, @telefono, @correo)";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@cedula", cliente.Cedula);
                comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@correo", cliente.Correo);

                AbrirSiEstaCerrada(conexion);
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Cliente cliente)
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "UPDATE Clientes SET Cedula=@cedula, Nombre=@nombre, " +
                                  "Telefono=@telefono, Correo=@correo WHERE IdCliente=@id";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@id", cliente.IdCliente);
                comando.Parameters.AddWithValue("@cedula", cliente.Cedula);
                comando.Parameters.AddWithValue("@nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@correo", cliente.Correo);

                AbrirSiEstaCerrada(conexion);
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idCliente)
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "DELETE FROM Clientes WHERE IdCliente=@id";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@id", idCliente);

                AbrirSiEstaCerrada(conexion);
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public DataTable Buscar(string texto)
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "SELECT * FROM Clientes WHERE Nombre LIKE @texto OR Cedula LIKE @texto";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                adaptador.SelectCommand.Parameters.AddWithValue("@texto", "%" + texto + "%");

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        public DataTable Listar()
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                SqlDataAdapter adaptador =
                    new SqlDataAdapter("SELECT * FROM Clientes", conexion);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
        }

        // NUEVO: Obtener clientes mediante una lista genérica.
        public List<Cliente> ListarClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "SELECT IdCliente, Cedula, Nombre, Telefono, Correo FROM Clientes";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                AbrirSiEstaCerrada(conexion);

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Cliente cliente = new Cliente();

                        cliente.IdCliente = Convert.ToInt32(lector["IdCliente"]);
                        cliente.Cedula = lector["Cedula"].ToString();
                        cliente.Nombre = lector["Nombre"].ToString();
                        cliente.Telefono = lector["Telefono"].ToString();
                        cliente.Correo = lector["Correo"].ToString();

                        lista.Add(cliente);
                    }
                }
            }

            return lista;
        }

        public bool ExisteCedula(string cedula, int idExcluir = 0)
        {
            using (SqlConnection conexion = conexionBD.ObtenerConexion())
            {
                string consulta = "SELECT COUNT(*) FROM Clientes WHERE Cedula=@cedula AND IdCliente<>@id";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@cedula", cedula);
                comando.Parameters.AddWithValue("@id", idExcluir);

                AbrirSiEstaCerrada(conexion);
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}
