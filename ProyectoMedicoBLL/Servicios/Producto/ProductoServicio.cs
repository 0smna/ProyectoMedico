using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoBLL.Servicios.Producto;
using ProyectoMedicoDAL.Data;
using ProyectoMedicoDAL.Repositorios.Generico;

public class ProductoServicio : IProductoServicio
{
    private readonly IMapper _mapper;
    private readonly IRepositorioGenerico<ProyectoMedicoDAL.Entidades.Producto> _repositorio;
    private readonly ProyectoMedicoDbContext _context;

    public ProductoServicio(
        IMapper mapper,
        IRepositorioGenerico<ProyectoMedicoDAL.Entidades.Producto> repositorio,
        ProyectoMedicoDbContext context)
    {
        _mapper = mapper;
        _repositorio = repositorio;
        _context = context;
    }

    public async Task<CustomResponse<List<ProductoDto>>> ObtenerProductosAsync()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .ToListAsync();

        var dtoList = _mapper.Map<List<ProductoDto>>(productos);

        return CustomResponse<List<ProductoDto>>.Ok(dtoList);
    }

    public async Task<CustomResponse<ProductoDto>> AgregarProductoAsync(ProductoDto productoDto)
    {
        if (productoDto == null)
            return CustomResponse<ProductoDto>.Fail("Producto inválido.", 400);

        if (productoDto.Precio <= 0)
            return CustomResponse<ProductoDto>.Fail("El precio debe ser mayor que 0.", 400);

        var producto = _mapper.Map<ProyectoMedicoDAL.Entidades.Producto>(productoDto);

        await _repositorio.AgregarAsync(producto);

        if (!await _repositorio.GuardarCambiosAsync())
            return CustomResponse<ProductoDto>.Fail("Error al guardar el producto.", 500);

        var categoria = await _context.Categorias
            .Where(c => c.Id == producto.CategoriaId)
            .Select(c => c.Nombre)
            .FirstOrDefaultAsync();

        var dto = _mapper.Map<ProductoDto>(producto);
        dto.CategoriaNombre = categoria ?? "";

        return CustomResponse<ProductoDto>.Ok(dto, "Producto agregado correctamente ✅");
    }

    public async Task<CustomResponse<ProductoDto>> ActualizarProductoAsync(ProductoDto productoDto)
    {
        if (productoDto == null || productoDto.Id <= 0)
            return CustomResponse<ProductoDto>.Fail("Datos inválidos.", 400);

        var producto = await _repositorio.ObtenerPorIdAsync(productoDto.Id);

        if (producto == null)
            return CustomResponse<ProductoDto>.Fail("Producto no encontrado.", 404);

        _mapper.Map(productoDto, producto);

        await _repositorio.ActualizarAsync(producto);

        if (!await _repositorio.GuardarCambiosAsync())
            return CustomResponse<ProductoDto>.Fail("Error al actualizar.", 500);

        return CustomResponse<ProductoDto>.Ok(productoDto, "Producto actualizado correctamente ✅");
    }

    public async Task<CustomResponse<ProductoDto>> EliminarProductoAsync(int id)
    {
        if (id <= 0)
            return CustomResponse<ProductoDto>.Fail("Id inválido.", 400);

        await _repositorio.EliminarAsync(id);

        if (!await _repositorio.GuardarCambiosAsync())
            return CustomResponse<ProductoDto>.Fail("Error al eliminar.", 500);

        return CustomResponse<ProductoDto>.Ok(null, "Producto eliminado correctamente ✅");
    }

    public async Task<CustomResponse<ProductoDto>> ObtenerProductoPorIdAsync(int id)
    {
        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (producto == null)
            return CustomResponse<ProductoDto>.Fail("Producto no encontrado.", 404);

        var dto = _mapper.Map<ProductoDto>(producto);

        return CustomResponse<ProductoDto>.Ok(dto);
    }
}