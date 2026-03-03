using Microsoft.AspNetCore.Mvc;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoBLL.Servicios.Categoria;

namespace ProyectoMedico.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoriaServicio _categoriaServicio;

        public CategoriaController(ICategoriaServicio categoriaServicio)
        {
            _categoriaServicio = categoriaServicio;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var response = await _categoriaServicio.ObtenerCategoriasAsync();

            return Json(new
            {
                data = response.Data
            });
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategoriaPorId(int id)
        {
            var response = await _categoriaServicio.ObtenerCategoriaPorIdAsync(id);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> AgregarCategoria(CategoriaDto categoria)
        {
            var response = await _categoriaServicio.AgregarCategoriaAsync(categoria);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarCategoria(CategoriaDto categoria)
        {
            var response = await _categoriaServicio.ActualizarCategoriaAsync(categoria);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje,
                data = response.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            var response = await _categoriaServicio.EliminarCategoriaAsync(id);

            return Json(new
            {
                esCorrecto = response.EsCorrecto,
                mensaje = response.Mensaje
            });
        }
    }
}