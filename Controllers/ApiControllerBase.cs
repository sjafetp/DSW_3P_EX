using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace DSW_3P_EX.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected int UsuarioId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id) && id > 0
        ? id : throw new UnauthorizedAccessException("Usuario no identificado.");
}