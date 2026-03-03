using System;
using System.Collections.Generic;
using System.Text;
using ProyectoMedicoBLL.Dtos;
using System.Threading.Tasks;

namespace ProyectoMedicoBLL.Servicios.Producto
{
    public interface IProductoServicio
    {
        Task<CustomResponse<List<ProductoDto>>> ObtenerProductosAsync();

        Task<CustomResponse<ProductoDto>> ObtenerProductoPorIdAsync(int id);

        Task<CustomResponse<ProductoDto>> AgregarProductoAsync(ProductoDto productoDto);

        Task<CustomResponse<ProductoDto>> ActualizarProductoAsync(ProductoDto productoDto);

        Task<CustomResponse<ProductoDto>> EliminarProductoAsync(int id);
    }
}
