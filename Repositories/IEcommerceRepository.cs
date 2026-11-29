using DSW_3P_EX.Models;
namespace DSW_3P_EX.Repositories;

public interface IEcommerceRepository
{
    List<T> ObtenerTodos<T>() where T : class, IEntidad;
    T? ObtenerPorId<T>(int id) where T : class, IEntidad;
    T Agregar<T>(T entidad) where T : class, IEntidad;
    bool Actualizar<T>(T entidad) where T : class, IEntidad;
    bool Eliminar<T>(int id) where T : class, IEntidad;
    TResultado EjecutarEnTransaccion<TResultado>(Func<TResultado> operacion);
}