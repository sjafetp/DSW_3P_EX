namespace DSW_3P_EX.Models;

public class Pedido : IEntidad
{
    public int Id { get; set; }
    public string Folio { get; set; } = "";
    public int UsuarioId { get; set; }
    public int DireccionId { get; set; }
    public string DireccionEnvio { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = "";
    public string Estado { get; set; } = "Pendiente";
}