using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoDAL.Repositorios.Generico;

namespace ProyectoMedicoBLL.Servicios.Categoria
{
    public class CategoriaServicio : ICategoriaServicio
    {
        private readonly IMapper _mapper;
        private readonly IRepositorioGenerico<ProyectoMedicoDAL.Entidades.Categoria> _repositorio;
        private readonly ProyectoMedicoDAL.Data.ProyectoMedicoDbContext _context;

        public CategoriaServicio(
            IMapper mapper,
            IRepositorioGenerico<ProyectoMedicoDAL.Entidades.Categoria> repositorio,
            ProyectoMedicoDAL.Data.ProyectoMedicoDbContext context)
        {
            _mapper = mapper;
            _repositorio = repositorio;
            _context = context;
        }

        public async Task<CustomResponse<List<CategoriaDto>>> ObtenerCategoriasAsync()
        {
            var categorias = await _repositorio.ObtenerTodosAsync();
            var dtoList = _mapper.Map<List<CategoriaDto>>(categorias);
            return CustomResponse<List<CategoriaDto>>.Ok(dtoList);
        }

        public async Task<CustomResponse<CategoriaDto>> ObtenerCategoriaPorIdAsync(int id)
        {
            if (id <= 0)
                return CustomResponse<CategoriaDto>.Fail("Id inválido.", 400);

            var categoria = await _repositorio.ObtenerPorIdAsync(id);
            if (categoria == null)
                return CustomResponse<CategoriaDto>.Fail("Categoría no encontrada.", 404);

            return CustomResponse<CategoriaDto>.Ok(_mapper.Map<CategoriaDto>(categoria));
        }

        public async Task<CustomResponse<CategoriaDto>> AgregarCategoriaAsync(CategoriaDto categoriaDto)
        {
            if (categoriaDto == null)
                return CustomResponse<CategoriaDto>.Fail("Categoría inválida.", 400);

            var categoria = _mapper.Map<ProyectoMedicoDAL.Entidades.Categoria>(categoriaDto);

            await _repositorio.AgregarAsync(categoria);

            if (!await _repositorio.GuardarCambiosAsync())
                return CustomResponse<CategoriaDto>.Fail("Error al guardar la categoría.", 500);

            return CustomResponse<CategoriaDto>.Ok(
                _mapper.Map<CategoriaDto>(categoria),
                "Categoría agregada correctamente ✅"
            );
        }

        public async Task<CustomResponse<CategoriaDto>> ActualizarCategoriaAsync(CategoriaDto categoriaDto)
        {
            if (categoriaDto == null || categoriaDto.Id <= 0)
                return CustomResponse<CategoriaDto>.Fail("Datos inválidos.", 400);

            var categoriaExistente = await _repositorio.ObtenerPorIdAsync(categoriaDto.Id);
            if (categoriaExistente == null)
                return CustomResponse<CategoriaDto>.Fail("Categoría no encontrada.", 404);

            _mapper.Map(categoriaDto, categoriaExistente);

            await _repositorio.ActualizarAsync(categoriaExistente);

            if (!await _repositorio.GuardarCambiosAsync())
                return CustomResponse<CategoriaDto>.Fail("Error al actualizar la categoría.", 500);

            return CustomResponse<CategoriaDto>.Ok(
                _mapper.Map<CategoriaDto>(categoriaExistente),
                "Categoría actualizada correctamente ✅"
            );
        }

        public async Task<CustomResponse<CategoriaDto>> EliminarCategoriaAsync(int id)
        {
            if (id <= 0)
                return CustomResponse<CategoriaDto>.Fail("Id inválido.", 400);

            bool tieneProductos = await _context.Productos
                .AnyAsync(p => p.CategoriaId == id);

            if (tieneProductos)
                return CustomResponse<CategoriaDto>.Fail(
                    "No se puede eliminar, la categoría tiene productos asociados.",
                    400
                );

            var categoria = await _repositorio.ObtenerPorIdAsync(id);
            if (categoria == null)
                return CustomResponse<CategoriaDto>.Fail("Categoría no encontrada.", 404);

            await _repositorio.EliminarAsync(id);

            if (!await _repositorio.GuardarCambiosAsync())
                return CustomResponse<CategoriaDto>.Fail("Error al eliminar la categoría.", 500);

            return CustomResponse<CategoriaDto>.Ok(
                null,
                "Categoría eliminada correctamente ✅"
            );
        }
    }
}