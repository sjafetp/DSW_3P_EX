using System.Text.Json.Serialization;
namespace DSW_3P_EX.DTOs;

public class RegistroDto
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Password { get; set; } = "";
    public string ConfirmarPassword { get; set; } = "";
}
public class LoginDto
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
public class PerfilActualizarDto
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
}
public record UsuarioDto(int Id, string Nombre, string Apellidos,
    string Email, string Telefono, string Rol, DateTime FechaRegistro, bool Activo);

public class LoginRespuestaDto
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = "";
    [JsonPropertyName("token_type")]
    public string TokenType { get; set; } = "Bearer";
    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }
    public UsuarioDto Usuario { get; set; } = null!;
}