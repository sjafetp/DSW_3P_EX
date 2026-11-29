using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface IUsuarioService
{
    UsuarioDto Registrar(RegistroDto dto);
    UsuarioDto? ValidarCredenciales(LoginDto dto);
    UsuarioDto? ObtenerPerfil(int usuarioId);
    UsuarioDto? ActualizarPerfil(int usuarioId, PerfilActualizarDto dto);
}