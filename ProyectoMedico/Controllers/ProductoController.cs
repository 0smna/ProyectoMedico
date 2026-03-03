using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoBLL.Servicios.Producto;
using ProyectoMedicoBLL.Servicios.Categoria;

namespace ProyectoMedico.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoServicio _productoServicio;
        private readonly ICategoriaServicio _categoriaServicio;

        public ProductoController(
            IProductoServicio productoServicio,
            ICategoriaServicio categoriaServicio)
        {
            _productoServicio = productoServicio;
            _categoriaServicio = categoriaServicio;
        }

        public async Task<IActionResult> Index()
        {
            await CargarCategorias();
            return View();
        }

        private async Task CargarCategorias()
        {
            var response = await _categoriaServicio.ObtenerCategoriasAsync();

            ViewBag.Categorias = new SelectList(
                response.Data,
                "Id",
                "Nombre"
            );
        }

        #region OBTENER

        [HttpGet]
        public async Task<IActionResult> ObtenerProductos()
        {
            var response = await _productoServicio.ObtenerProductosAsync();

            return Json(new
            {
                data = response.Data
            });
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerProductoPorId(int id)
        {
            var response = await _productoServicio.ObtenerProductoPorIdAsync(id);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        #endregion

        #region CRUD

        [HttpPost]
        public async Task<IActionResult> AgregarProducto(ProductoDto producto)
        {
            var response = await _productoServicio.AgregarProductoAsync(producto);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarProducto(ProductoDto producto)
        {
            var response = await _productoServicio.ActualizarProductoAsync(producto);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var response = await _productoServicio.EliminarProductoAsync(id);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje
            });
        }

        #endregion
    }
}