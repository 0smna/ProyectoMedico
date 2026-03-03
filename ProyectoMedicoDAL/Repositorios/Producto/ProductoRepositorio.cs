using Microsoft.EntityFrameworkCore;
using ProyectoMedicoDAL.Data;
using ProyectoMedicoDAL.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoMedicoDAL.Repositorios.Producto
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly ProyectoMedicoDbContext _context;

        public ProductoRepositorio(ProyectoMedicoDbContext context)
        {
            _context = context;
        }

        public bool AgregarProducto(Entidades.Producto producto)
        {
            _context.Productos.Add(producto);
            return _context.SaveChanges() > 0;
        }

        public bool ActualizarProducto(Entidades.Producto producto)
        {
            var existing = _context.Productos.Find(producto.Id);

            if (existing == null)
                return false;

            existing.Nombre = producto.Nombre;
            existing.Precio = producto.Precio;
            existing.CategoriaId = producto.CategoriaId;

            _context.Productos.Update(existing);

            return _context.SaveChanges() > 0;
        }

        public bool EliminarProducto(int id)
        {
            var existing = _context.Productos.Find(id);

            if (existing == null)
                return false;

            _context.Productos.Remove(existing);

            return _context.SaveChanges() > 0;
        }

        public Entidades.Producto ObtenerProductoPorId(int id)
        {
            var found = _context.Productos
                                .AsNoTracking()
                                .FirstOrDefault(p => p.Id == id);

            if (found == null)
                return null;

            return new Entidades.Producto
            {
                Id = found.Id,
                Nombre = found.Nombre,
                Precio = found.Precio,
                CategoriaId = found.CategoriaId
            };
        }

        public List<Entidades.Producto> ObtenerProductos()
        {
            return _context.Productos
                           .AsNoTracking()
                           .Select(p => new Entidades.Producto
                           {
                               Id = p.Id,
                               Nombre = p.Nombre,
                               Precio = p.Precio,
                               CategoriaId = p.CategoriaId
                           })
                           .ToList();
        }
    }
}