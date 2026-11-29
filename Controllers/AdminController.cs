using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminController : ControllerBase
{
    private readonly IPedidoService _pedidos;
    private readonly IAdminService _admin;
    public AdminController(IPedidoService pedidos, IAdminService admin)
    {
        _pedidos = pedidos;
        _admin = admin;
    }

    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(List<PedidoDto>), 200)]
    public IActionResult ObtenerPedidos([FromQuery] string? estado = null) => Ok(_pedidos.ObtenerTodosAdmin(estado));

    [HttpPut("pedidos/{id:int}/estado")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public IActionResult CambiarEstado(int id, CambiarEstadoPedidoDto dto) =>
        _pedidos.CambiarEstado(id, dto) ? NoContent() : NotFound();

    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenAdminDto), 200)]
    public IActionResult ObtenerResumen() => Ok(_admin.ObtenerResumen());
}