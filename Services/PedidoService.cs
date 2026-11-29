using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class PedidoService : IPedidoService
{
    private readonly IEcommerceRepository _repository;
    public PedidoService(IEcommerceRepository repository) => _repository = repository;

    public PedidoDto Crear(int usuarioId, CrearPedidoDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        if (dto.MetodoPago is not ("Tarjeta" or "Transferencia" or "ContraEntrega"))
            throw new ArgumentException("Metodo de pago invalido.");
        var direccion = _repository.ObtenerPorId<Direccion>(dto.DireccionId);
        if (direccion == null || direccion.UsuarioId != usuarioId || !direccion.Activa)
            throw new ArgumentException("Direccion de envio invalida.");
        var carrito = _repository.ObtenerTodos<Carrito>().FirstOrDefault(c => c.UsuarioId == usuarioId)
            ?? throw new ConflictoException("Carrito inexistente.");
        var items = _repository.ObtenerTodos<DetalleCarrito>().Where(i => i.CarritoId == carrito.Id).ToList();
        if (items.Count == 0) throw new ConflictoException("El carrito esta vacio.");

        var pedido = new Pedido
        {
            Folio = Guid.NewGuid().ToString("N"), UsuarioId = usuarioId, DireccionId = direccion.Id,
            DireccionEnvio = $"{direccion.Calle} {direccion.NumeroExterior} {direccion.NumeroInterior}, {direccion.Colonia}, {direccion.Ciudad}, {direccion.Estado}, CP {direccion.CodigoPostal}. {direccion.Referencias}",
            MetodoPago = dto.MetodoPago
        };
        var productos = new List<(DetalleCarrito Item, Producto Producto)>();
        foreach (var item in items)
        {
            var p = _repository.ObtenerPorId<Producto>(item.ProductoId)!;
            CarritoService.ValidarStock(p, item.Cantidad, _repository);
            pedido.Subtotal += p.Precio * item.Cantidad;
            productos.Add((item, p));
        }
        pedido.CostoEnvio = CarritoService.Envio(pedido.Subtotal);
        pedido.Total = pedido.Subtotal + pedido.CostoEnvio;
        if (pedido.Total > 9999999999999999.99m) throw new ConflictoException("Importe fuera de rango.");
        _repository.Agregar(pedido);

        foreach (var (item, p) in productos)
        {
            _repository.Agregar(new DetallePedido { PedidoId = pedido.Id, ProductoId = p.Id,
                Cantidad = item.Cantidad, PrecioUnitario = p.Precio, Subtotal = p.Precio * item.Cantidad });
            p.Stock -= item.Cantidad;
            _repository.Actualizar(p);
            _repository.Eliminar<DetalleCarrito>(item.Id);
        }
        carrito.FechaActualizacion = DateTime.UtcNow;
        _repository.Actualizar(carrito);
        return Mapear(pedido);
    });

    public List<PedidoDto> ObtenerTodos(int usuarioId) => _repository.ObtenerTodos<Pedido>()
        .Where(p => p.UsuarioId == usuarioId).OrderByDescending(p => p.Fecha).Select(Mapear).ToList();

    public PedidoDto? ObtenerPorId(int usuarioId, int id)
    {
        var p = _repository.ObtenerPorId<Pedido>(id);
        return p == null || p.UsuarioId != usuarioId ? null : Mapear(p);
    }

    public bool Cancelar(int usuarioId, int id) => _repository.EjecutarEnTransaccion(() =>
    {
        var p = _repository.ObtenerPorId<Pedido>(id);
        if (p == null || p.UsuarioId != usuarioId) return false;
        if (p.Estado != "Pendiente") throw new ConflictoException("Solo se cancelan pedidos pendientes.");
        return Cambiar(p, "Cancelado");
    });

    public List<PedidoDto> ObtenerTodosAdmin(string? estado = null) => _repository.ObtenerTodos<Pedido>()
        .Where(p => string.IsNullOrWhiteSpace(estado) || p.Estado == estado)
        .OrderByDescending(p => p.Fecha).Select(Mapear).ToList();

    public bool CambiarEstado(int id, CambiarEstadoPedidoDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var p = _repository.ObtenerPorId<Pedido>(id);
        if (p == null) return false;
        if (dto.Estado is not ("Pendiente" or "Pagado" or "Enviado" or "Entregado" or "Cancelado"))
            throw new ArgumentException("Estado invalido.");
        if (p.Estado == dto.Estado) return true;
        bool valido = (p.Estado, dto.Estado) is ("Pendiente", "Pagado") or ("Pagado", "Enviado")
            or ("Enviado", "Entregado") or ("Pendiente", "Cancelado") or ("Pagado", "Cancelado");
        if (!valido) throw new ConflictoException("Cambio de estado no permitido.");
        return Cambiar(p, dto.Estado);
    });

    private bool Cambiar(Pedido pedido, string estado)
    {
        if (estado == "Cancelado")
        {
            foreach (var d in _repository.ObtenerTodos<DetallePedido>().Where(d => d.PedidoId == pedido.Id))
            {
                var p = _repository.ObtenerPorId<Producto>(d.ProductoId)!;
                if ((long)p.Stock + d.Cantidad > int.MaxValue) throw new ConflictoException("Stock fuera de rango.");
                p.Stock += d.Cantidad;
                _repository.Actualizar(p);
            }
        }
        pedido.Estado = estado;
        return _repository.Actualizar(pedido);
    }

    private PedidoDto Mapear(Pedido p)
    {
        var detalles = _repository.ObtenerTodos<DetallePedido>().Where(d => d.PedidoId == p.Id)
            .Select(d => new DetallePedidoDto(d.Id, d.ProductoId,
                _repository.ObtenerPorId<Producto>(d.ProductoId)?.Nombre ?? "", d.Cantidad,
                d.PrecioUnitario, d.Subtotal)).ToList();
        return new PedidoDto(p.Id, p.Folio, p.UsuarioId, p.DireccionId, p.DireccionEnvio,
            p.Fecha, p.Subtotal, p.CostoEnvio, p.Total, p.MetodoPago, p.Estado, detalles);
    }
}