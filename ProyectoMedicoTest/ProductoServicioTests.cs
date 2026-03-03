using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using Xunit;
using ProyectoMedicoBLL;
using ProyectoMedicoBLL.Dtos;
using ProyectoMedicoBLL.Servicios.Producto;
using ProyectoMedicoDAL.Entidades;
using ProyectoMedicoDAL.Repositorios.Generico;

namespace ProyectoMedicoTest
{
    public class ProductoServicioTests
    {
        private readonly Mock<IRepositorioGenerico<Producto>> _repositorioMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ProductoServicio _productoServicio;

        public ProductoServicioTests()
        {
            _repositorioMock = new();
            _mapperMock = new();
            _productoServicio = new ProductoServicio(_mapperMock.Object, _repositorioMock.Object);
        }

        [Fact]
        public async Task AgregarProductoAsync_ReturnsBadRequest_WhenDtoIsNull()
        {
            var result = await _productoServicio.AgregarProductoAsync(null);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Producto.Null, result.Mensaje);
            Assert.Equal(400, result.CodigoStatus);
        }

        [Fact]
        public async Task AgregarProductoAsync_ReturnsServerError_WhenGuardarFails()
        {
            var dto = new ProductoDto { Id = 1, Nombre = "Ibuprofeno" };
            var entity = new Producto { Id = 1, Nombre = "Ibuprofeno" };

            _mapperMock.Setup(m => m.Map<Producto>(dto)).Returns(entity);
            _repositorioMock.Setup(r => r.GuardarCambiosAsync()).ReturnsAsync(false);

            var result = await _productoServicio.AgregarProductoAsync(dto);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Producto.ErrorGuardar, result.Mensaje);
            Assert.Equal(500, result.CodigoStatus);
        }

        [Fact]
        public async Task AgregarProductoAsync_Succeeds()
        {
            var dto = new ProductoDto { Id = 2, Nombre = "Paracetamol" };
            var entity = new Producto { Id = 2, Nombre = "Paracetamol" };

            _mapperMock.Setup(m => m.Map<Producto>(dto)).Returns(entity);
            _repositorioMock.Setup(r => r.GuardarCambiosAsync()).ReturnsAsync(true);

            var result = await _productoServicio.AgregarProductoAsync(dto);

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
        }

        [Fact]
        public async Task EliminarProductoAsync_ReturnsBadRequest_WhenIdIsZero()
        {
            var result = await _productoServicio.EliminarProductoAsync(0);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Producto.InvalidId, result.Mensaje);
            Assert.Equal(400, result.CodigoStatus);
        }

        [Fact]
        public async Task ObtenerProductoPorIdAsync_ReturnsNotFound_WhenNull()
        {
            _repositorioMock.Setup(r => r.ObtenerPorIdAsync(1))
                            .ReturnsAsync((Producto)null);

            var result = await _productoServicio.ObtenerProductoPorIdAsync(1);

            Assert.False(result.EsCorrecto);
            Assert.Equal(Constantes.Producto.NotFound, result.Mensaje);
            Assert.Equal(404, result.CodigoStatus);
        }

        [Fact]
        public async Task ObtenerProductoPorIdAsync_ReturnsDto_WhenExists()
        {
            var entity = new Producto { Id = 3, Nombre = "Amoxicilina" };
            var dto = new ProductoDto { Id = 3, Nombre = "Amoxicilina" };

            _repositorioMock.Setup(r => r.ObtenerPorIdAsync(3))
                            .ReturnsAsync(entity);

            _mapperMock.Setup(m => m.Map<ProductoDto>(entity))
                       .Returns(dto);

            var result = await _productoServicio.ObtenerProductoPorIdAsync(3);

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
            Assert.NotNull(result.Data);
            Assert.Equal(dto.Nombre, result.Data.Nombre);
        }

        [Fact]
        public async Task ObtenerProductosAsync_ReturnsList()
        {
            var entities = new List<Producto>
            {
                new Producto { Id = 4, Nombre = "Aspirina" },
                new Producto { Id = 5, Nombre = "Vitamina C" }
            };

            var dtos = new List<ProductoDto>
            {
                new ProductoDto { Id = 4, Nombre = "Aspirina" },
                new ProductoDto { Id = 5, Nombre = "Vitamina C" }
            };

            _repositorioMock.Setup(r => r.ObtenerTodosAsync())
                            .ReturnsAsync(entities);

            _mapperMock.Setup(m => m.Map<List<ProductoDto>>(entities))
                       .Returns(dtos);

            var result = await _productoServicio.ObtenerProductosAsync();

            Assert.True(result.EsCorrecto);
            Assert.Equal(200, result.CodigoStatus);
            Assert.Equal(2, result.Data.Count);
        }
    }
}