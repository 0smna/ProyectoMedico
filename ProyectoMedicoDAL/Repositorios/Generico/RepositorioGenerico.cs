using Microsoft.EntityFrameworkCore;
using ProyectoMedicoDAL.Data;
using ProyectoMedicoDAL.Repositorios.Generico;

public class RepositorioGenerico<T> : IRepositorioGenerico<T> where T : class
{
    private readonly ProyectoMedicoDbContext _context;
    private readonly DbSet<T> _dbSet;

    public RepositorioGenerico(ProyectoMedicoDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<List<T>> ObtenerTodosAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<T> ObtenerPorIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<bool> AgregarAsync(T entidad)
    {
        await _dbSet.AddAsync(entidad);
        return true;
    }

    public async Task<bool> ActualizarAsync(T entidad)
    {
        _dbSet.Update(entidad);
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var entidad = await ObtenerPorIdAsync(id);

        if (entidad == null)
            return false;

        _dbSet.Remove(entidad);
        return true;
    }

    public async Task<bool> GuardarCambiosAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}