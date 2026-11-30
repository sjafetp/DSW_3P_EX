using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;

namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IUsuarioService _service;

    private readonly IConfiguration _configuration;

    public AuthController(
        IUsuarioService service,
        IConfiguration configuration)
    {
        _service = service;
        _configuration = configuration;
    }

    // Registro de cliente
    [AllowAnonymous]
    [HttpPost("registro")]
    public IActionResult Registrar(RegistroDto dto)
    {
        var usuario = _service.Registrar(dto);

        return StatusCode(201, usuario);
    }

    // Inicio de sesion y generacion del JWT
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespuestaDto), 200)]
    [ProducesResponseType(401)]
    public IActionResult Login(LoginDto dto)
    {
        var usuario = _service.ValidarCredenciales(dto);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                detail = "Correo o contraseña incorrectos."
            });
        }

        var jwt = _configuration.GetSection("Jwt");

        int minutos = jwt.GetValue<int>(
            "ExpirationMinutes"
        );

        var clave = new SymmetricSecurityKey(
            Convert.FromBase64String(jwt["Key"]!)
        );

        var credenciales = new SigningCredentials(
            clave,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id.ToString()
            ),

            new Claim(
                ClaimTypes.Name,
                usuario.Nombre
            ),

            new Claim(
                ClaimTypes.Role,
                usuario.Rol
            )
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutos),
            signingCredentials: credenciales
        );

        return Ok(new LoginRespuestaDto
        {
            AccessToken = new JwtSecurityTokenHandler()
                .WriteToken(token),

            TokenType = "Bearer",

            ExpiresIn = minutos * 60,

            Usuario = usuario
        });
    }

    // Consultar perfil
    [Authorize]
    [HttpGet("perfil")]
    public IActionResult ObtenerPerfil()
    {
        var usuario = _service.ObtenerPerfil(UsuarioId);

        return usuario == null
            ? Unauthorized()
            : Ok(usuario);
    }

    // Actualizar perfil
    [Authorize]
    [HttpPut("perfil")]
    public IActionResult ActualizarPerfil(
        PerfilActualizarDto dto)
    {
        var usuario = _service.ActualizarPerfil(
            UsuarioId,
            dto
        );

        return usuario == null
            ? Unauthorized()
            : Ok(usuario);
    }
}