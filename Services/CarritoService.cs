using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class CarritoService : ICarritoService
{
    private readonly IEcommerceRepository _repository;
    public CarritoService(IEcommerceRepository repository) => _repository = repository;

    public CarritoDto Obtener(int usuarioId) => Construir(ObtenerCarrito(usuarioId));

    public CarritoDto AgregarItem(int usuarioId, AgregarItemCarritoDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var carrito = ObtenerCarrito(usuarioId);
        var p = _repository.ObtenerPorId<Producto>(dto.ProductoId)
            ?? throw new ArgumentException("Producto inexistente.");
        var item = _repository.ObtenerTodos<DetalleCarrito>()
            .FirstOrDefault(i => i.CarritoId == carrito.Id && i.ProductoId == p.Id);
        if (dto.Cantidad <= 0) throw new ArgumentException("Cantidad invalida.");
        long cantidad = (long)(item?.Cantidad ?? 0) + dto.Cantidad;
        ValidarStock(p, cantidad, _repository);
        if (item == null) _repository.Agregar(new DetalleCarrito { CarritoId = carrito.Id, ProductoId = p.Id, Cantidad = (int)cantidad });
        else { item.Cantidad = (int)cantidad; _repository.Actualizar(item); }
        return ActualizarCarrito(carrito);
    });

    public CarritoDto? ActualizarItem(int usuarioId, int id, ActualizarItemCarritoDto dto) =>
        _repository.EjecutarEnTransaccion<CarritoDto?>(() =>
    {
        var carrito = ObtenerCarrito(usuarioId);
        var item = _repository.ObtenerPorId<DetalleCarrito>(id);
        if (item == null || item.CarritoId != carrito.Id) return null;
        var p = _repository.ObtenerPorId<Producto>(item.ProductoId)!;
        ValidarStock(p, dto.Cantidad, _repository);
        item.Cantidad = dto.Cantidad;
        _repository.Actualizar(item);
        return ActualizarCarrito(carrito);
    });

    public CarritoDto? EliminarItem(int usuarioId, int id) => _repository.EjecutarEnTransaccion<CarritoDto?>(() =>
    {
        var carrito = ObtenerCarrito(usuarioId);
        var item = _repository.ObtenerPorId<DetalleCarrito>(id);
        if (item == null || item.CarritoId != carrito.Id) return null;
        _repository.Eliminar<DetalleCarrito>(id);
        return ActualizarCarrito(carrito);
    });

    private Carrito ObtenerCarrito(int usuarioId) => _repository.ObtenerTodos<Carrito>()
        .FirstOrDefault(c => c.UsuarioId == usuarioId) ?? throw new ConflictoException("Carrito inexistente.");

    private CarritoDto ActualizarCarrito(Carrito carrito)
    {
        carrito.FechaActualizacion = DateTime.UtcNow;
        _repository.Actualizar(carrito);
        return Construir(carrito);
    }

    internal static bool Disponible(Producto p, long cantidad, IEcommerceRepository repository) =>
        p.Activo && cantidad > 0 && cantidad <= p.Stock &&
        repository.ObtenerPorId<Categoria>(p.CategoriaId)?.Activa == true;

    internal static void ValidarStock(Producto p, long cantidad, IEcommerceRepository repository)
    {
        if (cantidad <= 0) throw new ArgumentException("Cantidad invalida.");
        if (!Disponible(p, cantidad, repository)) throw new ConflictoException("Producto inactivo o stock insuficiente.");
    }

    internal static decimal Envio(decimal subtotal) => subtotal == 0 || subtotal >= 999m ? 0m : 99m;

    private CarritoDto Construir(Carrito carrito)
    {
        var items = _repository.ObtenerTodos<DetalleCarrito>().Where(i => i.CarritoId == carrito.Id)
            .Select(i =>
            {
                var p = _repository.ObtenerPorId<Producto>(i.ProductoId)!;
                return new DetalleCarritoDto(i.Id, p.Id, p.Nombre, p.ImagenUrl, p.Precio, i.Cantidad,
                    p.Stock, Disponible(p, i.Cantidad, _repository), p.Precio * i.Cantidad);
            }).ToList();
        decimal subtotal = items.Sum(i => i.Subtotal);
        decimal envio = Envio(subtotal);
        return new CarritoDto(carrito.Id, carrito.UsuarioId, carrito.FechaActualizacion,
            items, items.Sum(i => i.Cantidad), subtotal, envio, subtotal + envio);
    }
}