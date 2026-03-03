using System.Collections.Generic;
using ProyectoMedicoDAL.Entidades;

namespace ProyectoMedicoDAL.Repositorios.Producto
{
    public interface IProductoRepositorio
    {
        List<Entidades.Producto> ObtenerProductos();
        Entidades.Producto ObtenerProductoPorId(int id);
        bool AgregarProducto(Entidades.Producto producto);
        bool ActualizarProducto(Entidades.Producto producto);
        bool EliminarProducto(int id);
    }
}