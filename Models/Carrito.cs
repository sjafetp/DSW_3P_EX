namespace DSW_3P_EX.Models;

public class Carrito : IEntidad
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
}