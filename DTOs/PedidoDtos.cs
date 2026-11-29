namespace DSW_3P_EX.DTOs;
public class CrearPedidoDto
{
    public int DireccionId { get; set; }
    public string MetodoPago { get; set; } = "";
}
public class CambiarEstadoPedidoDto
{
    public string Estado { get; set; } = "";
}
public record DetallePedidoDto(int Id, int ProductoId, string NombreProducto,
    int Cantidad, decimal PrecioUnitario, decimal Subtotal);
public record PedidoDto(int Id, string Folio, int UsuarioId, int DireccionId,
    string DireccionEnvio, DateTime Fecha, decimal Subtotal, decimal CostoEnvio,
    decimal Total, string MetodoPago, string Estado, List<DetallePedidoDto> Detalles);