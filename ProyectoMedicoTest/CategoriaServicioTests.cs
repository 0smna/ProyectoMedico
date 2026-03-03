using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using Xunit;
using ProyectoMedicoBLL;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoBLL.Servicios.Categoria;
using ProyectoMedicoDAL.Entidades;
using ProyectoMedicoDAL.Repositorios.Generico;

namespace ProyectoMedicoTest
{
    public class CategoriaServicioTests
    {
        private readonly Mock<IRepositorioGenerico<Categoria>> _repositorioMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CategoriaServicio _categoriaServicio;

        public CategoriaServicioTests()
        {
            _repositorioMock = new();
            _mapperMock = new();
            _categoriaServicio = new CategoriaServicio(_mapperMock.Object, _repositorioMock.Object);
        }

        [Fact]
        public async Task AgregarCategoriaAsync_ReturnsBadRequest_WhenDtoIsNull()
        {
            var result = await _categoriaServicio.AgregarCategoriaAsync(null);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Categoria.Null, result.Mensaje);
            Assert.Equal(400, result.CodigoStatus);
        }

        [Fact]
        public async Task AgregarCategoriaAsync_ReturnsServerError_WhenGuardarFails()
        {
            var dto = new CategoriaDto { Id = 1, Nombre = "Analgésicos" };
            var entity = new Categoria { Id = 1, Nombre = "Analgésicos" };

            _mapperMock.Setup(m => m.Map<Categoria>(dto)).Returns(entity);
            _repositorioMock.Setup(r => r.GuardarCambiosAsync()).ReturnsAsync(false);

            var result = await _categoriaServicio.AgregarCategoriaAsync(dto);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Categoria.ErrorGuardar, result.Mensaje);
            Assert.Equal(500, result.CodigoStatus);
        }

        [Fact]
        public async Task AgregarCategoriaAsync_Succeeds()
        {
            var dto = new CategoriaDto { Id = 2, Nombre = "Antibióticos" };
            var entity = new Categoria { Id = 2, Nombre = "Antibióticos" };

            _mapperMock.Setup(m => m.Map<Categoria>(dto)).Returns(entity);
            _repositorioMock.Setup(r => r.GuardarCambiosAsync()).ReturnsAsync(true);

            var result = await _categoriaServicio.AgregarCategoriaAsync(dto);

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
        }

        [Fact]
        public async Task EliminarCategoriaAsync_ReturnsBadRequest_WhenIdIsZero()
        {
            var result = await _categoriaServicio.EliminarCategoriaAsync(0);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Categoria.InvalidId, result.Mensaje);
            Assert.Equal(400, result.CodigoStatus);
        }

        [Fact]
        public async Task ObtenerCategoriaPorIdAsync_ReturnsNotFound_WhenNull()
        {
            _repositorioMock.Setup(r => r.ObtenerPorIdAsync(1))
                            .ReturnsAsync((Categoria)null);

            var result = await _categoriaServicio.ObtenerCategoriaPorIdAsync(1);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Categoria.NotFound, result.Mensaje);
            Assert.Equal(404, result.CodigoStatus);
        }

        [Fact]
        public async Task ObtenerCategoriaPorIdAsync_ReturnsDto_WhenExists()
        {
            var entity = new Categoria { Id = 3, Nombre = "Vitaminas" };
            var dto = new CategoriaDto { Id = 3, Nombre = "Vitaminas" };

            _repositorioMock.Setup(r => r.ObtenerPorIdAsync(3))
                            .ReturnsAsync(entity);

            _mapperMock.Setup(m => m.Map<CategoriaDto>(entity))
                       .Returns(dto);

            var result = await _categoriaServicio.ObtenerCategoriaPorIdAsync(3);

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
            Assert.NotNull(result.Data);
            Assert.Equal(dto.Nombre, result.Data.Nombre);
        }

        [Fact]
        public async Task ObtenerCategoriasAsync_ReturnsList()
        {
            var entities = new List<Categoria>
            {
                new Categoria { Id = 4, Nombre = "Jarabes" },
                new Categoria { Id = 5, Nombre = "Inyectables" }
            };

            var dtos = new List<CategoriaDto>
            {
                new CategoriaDto { Id = 4, Nombre = "Jarabes" },
                new CategoriaDto { Id = 5, Nombre = "Inyectables" }
            };

            _repositorioMock.Setup(r => r.ObtenerTodosAsync())
                            .ReturnsAsync(entities);

            _mapperMock.Setup(m => m.Map<List<CategoriaDto>>(entities))
                       .Returns(dtos);

            var result = await _categoriaServicio.ObtenerCategoriasAsync();

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
            Assert.Equal(2, result.Data.Count);
        }
    }
}