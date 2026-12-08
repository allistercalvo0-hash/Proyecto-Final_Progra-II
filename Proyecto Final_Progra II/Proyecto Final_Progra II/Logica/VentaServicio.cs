
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using GestionProductosVentas.Datos;

namespace GestionProductosVentas.Logica
{
    public class DetalleVentaTemporal
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
    }

    public class VentaServicio
    {
        private readonly Conexion conexion = new Conexion();

        public DataTable ObtenerProductosDisponibles()
        {
            DataTable tabla = new DataTable();

            string sql = @"
                SELECT IdProducto, Codigo, Nombre, Precio, Stock
                FROM Productos
                WHERE Stock > 0
                ORDER BY Nombre";

            using (SqlConnection cn = conexion.ObtenerConexion())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, cn))
            {
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public int RegistrarVenta(
            int idCliente,
            List<DetalleVentaTemporal> detalles)
        {
            if (idCliente <= 0)
                throw new InvalidOperationException(
                    "Debe seleccionar un cliente.");

            if (detalles == null || detalles.Count == 0)
                throw new InvalidOperationException(
                    "Debe agregar productos a la venta.");

            foreach (DetalleVentaTemporal detalle in detalles)
            {
                if (detalle.IdProducto <= 0 || detalle.Cantidad <= 0)
                    throw new InvalidOperationException(
                        "Los productos y cantidades deben ser válidos.");
            }

            for (int i = 0; i < detalles.Count; i++)
            {
                for (int j = i + 1; j < detalles.Count; j++)
                {
                    if (detalles[i].IdProducto == detalles[j].IdProducto)
                        throw new InvalidOperationException(
                            "No agregue el mismo producto dos veces.");
                }
            }

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                cn.Open();

                using (SqlTransaction transaccion = cn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0;

                        List<decimal> subtotales = new List<decimal>();

                        // Consultar precios y comprobar existencias.
                        foreach (DetalleVentaTemporal detalle in detalles)
                        {
                            string sqlProducto = @"
                                SELECT Precio, Stock
                                FROM Productos WITH (UPDLOCK, ROWLOCK)
                                WHERE IdProducto = @idProducto";

                            decimal precio;
                            int stock;

                            using (SqlCommand cmd = new SqlCommand(
                                sqlProducto, cn, transaccion))
                            {
                                cmd.Parameters.Add("@idProducto",
                                    SqlDbType.Int).Value = detalle.IdProducto;

                                using (SqlDataReader lector = cmd.ExecuteReader())
                                {
                                    if (!lector.Read())
                                        throw new InvalidOperationException(
                                            "Uno de los productos no existe.");

                                    precio = lector.GetDecimal(0);
                                    stock = lector.GetInt32(1);
                                }
                            }

                            if (stock < detalle.Cantidad)
                                throw new InvalidOperationException(
                                    "Stock insuficiente para el producto ID "
                                    + detalle.IdProducto + ".");

                            decimal subtotal = precio * detalle.Cantidad;

                            subtotales.Add(subtotal);
                            total += subtotal;
                        }

                        // Registrar encabezado de la venta.
                        int idVenta;

                        string sqlVenta = @"
                            INSERT INTO Ventas (IdCliente, Fecha, Total)
                            VALUES (@idCliente, @fecha, @total);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlVenta, cn, transaccion))
                        {
                            cmd.Parameters.Add("@idCliente",
                                SqlDbType.Int).Value = idCliente;

                            cmd.Parameters.Add("@fecha",
                                SqlDbType.DateTime).Value = DateTime.Now;

                            cmd.Parameters.Add("@total",
                                SqlDbType.Decimal).Value = total;

                            cmd.Parameters["@total"].Precision = 10;
                            cmd.Parameters["@total"].Scale = 2;

                            idVenta = (int)cmd.ExecuteScalar();
                        }

                        // Registrar detalles y descontar inventario.
                        for (int i = 0; i < detalles.Count; i++)
                        {
                            DetalleVentaTemporal detalle = detalles[i];

                            string sqlDetalle = @"
                                INSERT INTO DetalleVenta
                                (IdVenta, IdProducto, Cantidad, Subtotal)
                                VALUES
                                (@idVenta, @idProducto, @cantidad, @subtotal)";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlDetalle, cn, transaccion))
                            {
                                cmd.Parameters.Add("@idVenta",
                                    SqlDbType.Int).Value = idVenta;

                                cmd.Parameters.Add("@idProducto",
                                    SqlDbType.Int).Value = detalle.IdProducto;

                                cmd.Parameters.Add("@cantidad",
                                    SqlDbType.Int).Value = detalle.Cantidad;

                                cmd.Parameters.Add("@subtotal",
                                    SqlDbType.Decimal).Value = subtotales[i];

                                cmd.Parameters["@subtotal"].Precision = 10;
                                cmd.Parameters["@subtotal"].Scale = 2;

                                cmd.ExecuteNonQuery();
                            }

                            string sqlStock = @"
                                UPDATE Productos
                                SET Stock = Stock - @cantidad
                                WHERE IdProducto = @idProducto
                                AND Stock >= @cantidad";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlStock, cn, transaccion))
                            {
                                cmd.Parameters.Add("@cantidad",
                                    SqlDbType.Int).Value = detalle.Cantidad;

                                cmd.Parameters.Add("@idProducto",
                                    SqlDbType.Int).Value = detalle.IdProducto;

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException(
                                        "No fue posible actualizar el inventario.");
                            }
                        }

                        transaccion.Commit();

                        return idVenta;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
