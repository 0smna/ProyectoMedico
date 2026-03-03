using System.Collections.Generic;
using ProyectoMedicoDAL.Entidades;

namespace ProyectoMedicoDAL.Repositorios.Categoria
{
    public interface ICategoriaRepositorio
    {
        List<Entidades.Categoria> ObtenerCategorias();
        Entidades.Categoria ObtenerCategoriaPorId(int id);
        bool AgregarCategoria(Entidades.Categoria categoria);
        bool ActualizarCategoria(Entidades.Categoria categoria);
        bool EliminarCategoria(int id);
    }
}