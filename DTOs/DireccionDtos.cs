namespace DSW_3P_EX.DTOs;
public class DireccionGuardarDto
{
    public string Calle { get; set; } = "";
    public string NumeroExterior { get; set; } = "";
    public string NumeroInterior { get; set; } = "";
    public string Colonia { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string Estado { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string Referencias { get; set; } = "";
    public bool Predeterminada { get; set; }
}
public record DireccionDto(int Id, int UsuarioId, string Calle, string NumeroExterior,
    string NumeroInterior, string Colonia, string Ciudad, string Estado,
    string CodigoPostal, string Referencias, bool Predeterminada, bool Activa);
    