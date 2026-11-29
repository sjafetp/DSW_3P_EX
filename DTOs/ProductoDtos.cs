namespace DSW_3P_EX.DTOs;
public class ProductoGuardarDto
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string ImagenUrl { get; set; } = "";
    public int CategoriaId { get; set; }
    public bool Activo { get; set; } = true;
}
public record ProductoDto(int Id, string Nombre, string Descripcion, decimal Precio,
    int Stock, string ImagenUrl, int CategoriaId, string CategoriaNombre,
    bool Activo, DateTime FechaAlta);