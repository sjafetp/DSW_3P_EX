using System.Text.Json;
using DSW_3P_EX.Data;
using DSW_3P_EX.Models;
namespace DSW_3P_EX.Repositories;

public class EcommerceJsonRepository : IEcommerceRepository
{
    private readonly string _ruta;
    private static readonly object Bloqueo = new();
    private EcommerceJsonData? _transaccion;
    private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public EcommerceJsonRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "ecommerce.json");
        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);
        lock (Bloqueo)
        {
            if (!File.Exists(_ruta)) Guardar(new EcommerceJsonData());
        }
    }

    private EcommerceJsonData Leer() => _transaccion ??
        JsonSerializer.Deserialize<EcommerceJsonData>(File.ReadAllText(_ruta), Opciones)
        ?? throw new InvalidDataException("Archivo JSON invalido.");

    private void Guardar(EcommerceJsonData datos)
    {
        File.WriteAllText(_ruta + ".tmp", JsonSerializer.Serialize(datos, Opciones));
        File.Move(_ruta + ".tmp", _ruta, true);
    }

    private void Persistir(EcommerceJsonData datos)
    {
        if (_transaccion == null) Guardar(datos);
    }

    private static List<T> Lista<T>(EcommerceJsonData datos) where T : class, IEntidad
    {
        object lista = typeof(T).Name switch
        {
            nameof(Usuario) => datos.Usuarios,
            nameof(Categoria) => datos.Categorias,
            nameof(Producto) => datos.Productos,
            nameof(Direccion) => datos.Direcciones,
            nameof(Carrito) => datos.Carritos,
            nameof(DetalleCarrito) => datos.DetallesCarrito,
            nameof(Pedido) => datos.Pedidos,
            nameof(DetallePedido) => datos.DetallesPedido,
            _ => throw new InvalidOperationException("Entidad no soportada.")
        };
        return (List<T>)lista;
    }

    public List<T> ObtenerTodos<T>() where T : class, IEntidad
    {
        lock (Bloqueo) return Lista<T>(Leer()).ToList();
    }

    public T? ObtenerPorId<T>(int id) where T : class, IEntidad
    {
        lock (Bloqueo) return Lista<T>(Leer()).FirstOrDefault(e => e.Id == id);
    }

    public T Agregar<T>(T entidad) where T : class, IEntidad
    {
        lock (Bloqueo)
        {
            var datos = Leer();
            var lista = Lista<T>(datos);
            var tipo = typeof(T).Name;
            int maximo = lista.Count == 0 ? 0 : lista.Max(e => e.Id);
            entidad.Id = checked(Math.Max(maximo, datos.UltimosIds.GetValueOrDefault(tipo)) + 1);
            datos.UltimosIds[tipo] = entidad.Id;
            lista.Add(entidad);
            Persistir(datos);
            return entidad;
        }
    }

    public bool Actualizar<T>(T entidad) where T : class, IEntidad
    {
        lock (Bloqueo)
        {
            var datos = Leer();
            var lista = Lista<T>(datos);
            int indice = lista.FindIndex(e => e.Id == entidad.Id);
            if (indice == -1) return false;
            lista[indice] = entidad;
            Persistir(datos);
            return true;
        }
    }

    public bool Eliminar<T>(int id) where T : class, IEntidad
    {
        lock (Bloqueo)
        {
            var datos = Leer();
            if (Lista<T>(datos).RemoveAll(e => e.Id == id) == 0) return false;
            Persistir(datos);
            return true;
        }
    }

    public TResultado EjecutarEnTransaccion<TResultado>(Func<TResultado> operacion)
    {
        lock (Bloqueo)
        {
            _transaccion = Leer();
            try
            {
                var resultado = operacion();
                Guardar(_transaccion);
                return resultado;
            }
            finally { _transaccion = null; }
        }
    }
}