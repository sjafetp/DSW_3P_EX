namespace DSW_3P_EX.DTOs;
public class AgregarItemCarritoDto
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
}
public class ActualizarItemCarritoDto
{
    public int Cantidad { get; set; }
}
public record DetalleCarritoDto(int Id, int ProductoId, string Nombre, string ImagenUrl,
    decimal PrecioUnitario, int Cantidad, int StockDisponible, bool Disponible, decimal Subtotal);
public record CarritoDto(int Id, int UsuarioId, DateTime FechaActualizacion,
    List<DetalleCarritoDto> Items, int CantidadTotal, decimal Subtotal,
    decimal CostoEnvio, decimal Total);
    