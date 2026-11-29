using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IUsuarioService _service;
    public AuthController(IUsuarioService service) => _service = service;

    [AllowAnonymous]
    [HttpPost("registro")]
    [ProducesResponseType(typeof(UsuarioDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult Registrar(RegistroDto dto) => StatusCode(201, _service.Registrar(dto));

    // POST api/auth/login se implementara al generar JWT.

    [Authorize]
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(UsuarioDto), 200)]
    public IActionResult ObtenerPerfil()
    {
        var usuario = _service.ObtenerPerfil(UsuarioId);
        return usuario == null ? Unauthorized() : Ok(usuario);
    }

    [Authorize]
    [HttpPut("perfil")]
    [ProducesResponseType(typeof(UsuarioDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult ActualizarPerfil(PerfilActualizarDto dto)
    {
        var usuario = _service.ActualizarPerfil(UsuarioId, dto);
        return usuario == null ? Unauthorized() : Ok(usuario);
    }
}