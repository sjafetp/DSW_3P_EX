namespace DSW_3P_EX.DTOs;
public class CategoriaGuardarDto
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool Activa { get; set; } = true;
}
public record CategoriaDto(int Id, string Nombre, string Descripcion, bool Activa);