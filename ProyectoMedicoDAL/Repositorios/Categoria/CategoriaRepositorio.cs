using Microsoft.EntityFrameworkCore;
using ProyectoMedicoDAL.Data;
using ProyectoMedicoDAL.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoMedicoDAL.Repositorios.Categoria
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly ProyectoMedicoDbContext _context;

        public CategoriaRepositorio(ProyectoMedicoDbContext context)
        {
            _context = context;
        }

        public bool AgregarCategoria(Entidades.Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            return _context.SaveChanges() > 0;
        }

        public bool ActualizarCategoria(Entidades.Categoria categoria)
        {
            var existing = _context.Categorias.Find(categoria.Id);

            if (existing == null)
                return false;

            existing.Nombre = categoria.Nombre;

            _context.Categorias.Update(existing);

            return _context.SaveChanges() > 0;
        }

        public bool EliminarCategoria(int id)
        {
            var existing = _context.Categorias.Find(id);

            if (existing == null)
                return false;

            _context.Categorias.Remove(existing);

            return _context.SaveChanges() > 0;
        }

        public Entidades.Categoria ObtenerCategoriaPorId(int id)
        {
            var found = _context.Categorias
                                .AsNoTracking()
                                .FirstOrDefault(c => c.Id == id);

            if (found == null)
                return null;

            return new Entidades.Categoria
            {
                Id = found.Id,
                Nombre = found.Nombre
            };
        }

        public List<Entidades.Categoria> ObtenerCategorias()
        {
            return _context.Categorias
                           .AsNoTracking()
                           .Select(c => new Entidades.Categoria
                           {
                               Id = c.Id,
                               Nombre = c.Nombre
                           })
                           .ToList();
        }
    }
}