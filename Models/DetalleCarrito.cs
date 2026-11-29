namespace DSW_3P_EX.Models;

public class DetalleCarrito : IEntidad
{
    public int Id { get; set; }
    public int CarritoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
}