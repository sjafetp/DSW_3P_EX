using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class ProductoService : IProductoService
{
    private readonly IEcommerceRepository _repository;
    public ProductoService(IEcommerceRepository repository) => _repository = repository;

    public List<ProductoDto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false)
    {
        var categorias = _repository.ObtenerTodos<Categoria>().ToDictionary(c => c.Id);
        return _repository.ObtenerTodos<Producto>()
            .Where(p => incluirInactivos || (p.Activo && categorias.GetValueOrDefault(p.CategoriaId)?.Activa == true))
            .Where(p => categoriaId == null || p.CategoriaId == categoriaId)
            .Where(p => string.IsNullOrWhiteSpace(buscar) || p.Nombre.Contains(buscar.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(p => Mapear(p, categorias.GetValueOrDefault(p.CategoriaId)?.Nombre ?? "")).ToList();
    }

    public ProductoDto? ObtenerPorId(int id, bool incluirInactivos = false)
    {
        var p = _repository.ObtenerPorId<Producto>(id);
        if (p == null) return null;
        var c = _repository.ObtenerPorId<Categoria>(p.CategoriaId);
        if (!incluirInactivos && (!p.Activo || c?.Activa != true)) return null;
        return Mapear(p, c?.Nombre ?? "");
    }

    public ProductoDto Agregar(ProductoGuardarDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var p = new Producto();
        var c = Asignar(p, dto);
        _repository.Agregar(p);
        return Mapear(p, c.Nombre);
    });

    public bool Actualizar(int id, ProductoGuardarDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var p = _repository.ObtenerPorId<Producto>(id);
        if (p == null) return false;
        Asignar(p, dto);
        return _repository.Actualizar(p);
    });

    public bool Eliminar(int id) => _repository.EjecutarEnTransaccion(() =>
    {
        var p = _repository.ObtenerPorId<Producto>(id);
        if (p == null) return false;
        p.Activo = false;
        return _repository.Actualizar(p);
    });

    private Categoria Asignar(Producto p, ProductoGuardarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Descripcion))
            throw new ArgumentException("Nombre y descripcion obligatorios.");
        if (dto.Precio <= 0 || decimal.Round(dto.Precio, 2) != dto.Precio || dto.Precio > 9999999999999999.99m)
            throw new ArgumentException("Precio invalido: debe ser positivo y tener hasta dos decimales.");
        if (dto.Stock < 0) throw new ArgumentException("El stock no puede ser negativo.");
        if (!Uri.TryCreate(dto.ImagenUrl, UriKind.Absolute, out var url) ||
            (url.Scheme != "http" && url.Scheme != "https"))
            throw new ArgumentException("La imagen debe ser una URL HTTP o HTTPS.");
        var c = _repository.ObtenerPorId<Categoria>(dto.CategoriaId)
            ?? throw new ArgumentException("La categoria no existe.");
        if (dto.Activo && !c.Activa) throw new ConflictoException("Categoria inactiva.");
        p.Nombre = dto.Nombre.Trim(); p.Descripcion = dto.Descripcion; p.Precio = dto.Precio;
        p.Stock = dto.Stock; p.ImagenUrl = dto.ImagenUrl; p.CategoriaId = dto.CategoriaId; p.Activo = dto.Activo;
        return c;
    }

    internal static ProductoDto Mapear(Producto p, string categoria) => new(p.Id, p.Nombre,
        p.Descripcion, p.Precio, p.Stock, p.ImagenUrl, p.CategoriaId, categoria, p.Activo, p.FechaAlta);
}