
using System;
using System.Data;
using GestionProductosVentas.Datos;

namespace GestionProductosVentas.Logica
{
    public class ProductoServicio
    {
        private readonly ProductoDatos datos = new ProductoDatos();

        public void Registrar(Producto producto)
        {
            ValidarReglas(producto);
            datos.Insertar(producto);
        }

        public void Modificar(Producto producto)
        {
            ValidarReglas(producto);
            datos.Actualizar(producto);
        }

        public void Eliminar(int idProducto)
        {
            if (idProducto <= 0)
                throw new InvalidOperationException("Seleccione un producto válido.");

            datos.Eliminar(idProducto);
        }

        public DataTable ListarProductos()
        {
            return datos.ObtenerTodos();
        }

        public DataTable BuscarProductos(string texto)
        {
            return datos.Buscar(texto ?? "");
        }

        public DataTable ListarCategorias()
        {
            return datos.ObtenerCategorias();
        }

        private void ValidarReglas(Producto producto)
        {
            if (producto == null)
                throw new InvalidOperationException("Producto inválido.");

            if (string.IsNullOrWhiteSpace(producto.Codigo))
                throw new InvalidOperationException("Ingrese el código.");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new InvalidOperationException("Ingrese el nombre.");

            if (producto.Precio <= 0)
                throw new InvalidOperationException("El precio debe ser mayor que cero.");

            if (producto.Stock < 0)
                throw new InvalidOperationException("El stock no puede ser negativo.");

            if (producto.IdCategoria <= 0)
                throw new InvalidOperationException("Seleccione una categoría.");

            if (datos.ExisteCodigo(producto.Codigo, producto.IdProducto))
                throw new InvalidOperationException(
                    "Ya existe un producto con ese código.");
        }
    }
}
