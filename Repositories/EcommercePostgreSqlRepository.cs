using System.Data;
using Microsoft.EntityFrameworkCore;
using DSW_3P_EX.Data;
using DSW_3P_EX.Models;

namespace DSW_3P_EX.Repositories;

public class EcommercePostgreSqlRepository
    : IEcommerceRepository
{
    private readonly PostgreSqlDbContext _context;

    public EcommercePostgreSqlRepository(
        PostgreSqlDbContext context)
    {
        _context = context;
    }

    public List<T> ObtenerTodos<T>()
        where T : class, IEntidad
    {
        return _context.Set<T>()
            .AsNoTracking()
            .ToList();
    }

    public T? ObtenerPorId<T>(int id)
        where T : class, IEntidad
    {
        return _context.Set<T>()
            .AsNoTracking()
            .FirstOrDefault(e =>
                EF.Property<int>(e, "Id") == id
            );
    }

    public T Agregar<T>(T entidad)
        where T : class, IEntidad
    {
        entidad.Id = 0;

        _context.Set<T>().Add(entidad);
        _context.SaveChanges();

        _context.Entry(entidad).State =
            EntityState.Detached;

        return entidad;
    }

    public bool Actualizar<T>(T entidad)
        where T : class, IEntidad
    {
        var actual = _context.Set<T>()
            .Find(entidad.Id);

        if (actual == null)
            return false;

        _context.Entry(actual)
            .CurrentValues.SetValues(entidad);

        _context.SaveChanges();

        _context.Entry(actual).State =
            EntityState.Detached;

        return true;
    }

    public bool Eliminar<T>(int id)
        where T : class, IEntidad
    {
        var entidad = _context.Set<T>().Find(id);

        if (entidad == null)
            return false;

        _context.Set<T>().Remove(entidad);
        _context.SaveChanges();

        return true;
    }

    public TResultado EjecutarEnTransaccion<TResultado>(
        Func<TResultado> operacion)
    {
        using var transaccion = _context.Database
            .BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var resultado = operacion();

            transaccion.Commit();

            return resultado;
        }
        catch
        {
            transaccion.Rollback();

            _context.ChangeTracker.Clear();

            throw;
        }
    }
}