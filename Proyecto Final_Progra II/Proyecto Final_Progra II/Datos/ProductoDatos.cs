
using System.Data;
using Microsoft.Data.SqlClient;
using GestionProductosVentas.Logica;

namespace GestionProductosVentas.Datos
{
    public class ProductoDatos
    {
        private readonly Conexion conexion = new Conexion();

        public void Insertar(Producto producto)
        {
            string sql = @"INSERT INTO Productos
                (Codigo, Nombre, Precio, Stock, IdCategoria)
                VALUES
                (@codigo, @nombre, @precio, @stock, @idCategoria)";

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                AgregarParametros(cmd, producto);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto producto)
        {
            string sql = @"UPDATE Productos
                SET Codigo=@codigo,
                    Nombre=@nombre,
                    Precio=@precio,
                    Stock=@stock,
                    IdCategoria=@idCategoria
                WHERE IdProducto=@idProducto";

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                AgregarParametros(cmd, producto);
                cmd.Parameters.AddWithValue("@idProducto", producto.IdProducto);

                cn.Open();

                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("El producto ya no existe.");
            }
        }

        public void Eliminar(int idProducto)
        {
            string sql = "DELETE FROM Productos WHERE IdProducto=@id";

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@id", idProducto);
                cn.Open();

                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("El producto ya no existe.");
            }
        }

        public DataTable ObtenerTodos()
        {
            return Consultar("", "");
        }

        public DataTable Buscar(string texto)
        {
            return Consultar(
                "WHERE p.Codigo LIKE @texto OR p.Nombre LIKE @texto",
                texto);
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            string sql = @"SELECT COUNT(*)
                FROM Productos
                WHERE Codigo=@codigo AND IdProducto<>@id";

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@id", idExcluir);

                cn.Open();

                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public DataTable ObtenerCategorias()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(
                "SELECT IdCategoria, Nombre FROM Categorias ORDER BY Nombre", cn))
            {
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        private DataTable Consultar(string filtro, string texto)
        {
            string sql = @"SELECT
                p.IdProducto,
                p.Codigo,
                p.Nombre,
                p.Precio,
                p.Stock,
                p.IdCategoria,
                c.Nombre AS Categoria
                FROM Productos p
                INNER JOIN Categorias c
                ON c.IdCategoria=p.IdCategoria "
                + filtro + " ORDER BY p.Nombre";

            DataTable tabla = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, cn))
            {
                if (!string.IsNullOrEmpty(filtro))
                {
                    adaptador.SelectCommand.Parameters.AddWithValue(
                        "@texto", "%" + texto + "%");
                }

                adaptador.Fill(tabla);
            }

            return tabla;
        }

        private void AgregarParametros(SqlCommand cmd, Producto producto)
        {
            cmd.Parameters.AddWithValue("@codigo", producto.Codigo);
            cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@precio", producto.Precio);
            cmd.Parameters.AddWithValue("@stock", producto.Stock);
            cmd.Parameters.AddWithValue("@idCategoria", producto.IdCategoria);
        }
    }
}
