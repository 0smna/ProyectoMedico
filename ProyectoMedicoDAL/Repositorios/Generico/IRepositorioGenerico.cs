using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProyectoMedicoDAL.Repositorios.Generico
{
    public interface IRepositorioGenerico<T> where T : class
    {
        Task<List<T>> ObtenerTodosAsync();
        Task<T> ObtenerPorIdAsync(int id);
        Task<bool> AgregarAsync(T entidad);
        Task<bool> ActualizarAsync(T entidad);
        Task<bool> EliminarAsync(int id);
        Task<bool> GuardarCambiosAsync();
    }
}