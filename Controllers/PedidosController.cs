using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize(Roles = "Cliente")]
public class PedidosController : ApiControllerBase
{
    private readonly IPedidoService _service;
    public PedidosController(IPedidoService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(PedidoDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult Crear(CrearPedidoDto dto)
    {
        var pedido = _service.Crear(UsuarioId, dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, pedido);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PedidoDto>), 200)]
    public IActionResult ObtenerTodos() => Ok(_service.ObtenerTodos(UsuarioId));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PedidoDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var pedido = _service.ObtenerPorId(UsuarioId, id);
        return pedido == null ? NotFound() : Ok(pedido);
    }

    [HttpPut("{id:int}/cancelar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public IActionResult Cancelar(int id) => _service.Cancelar(UsuarioId, id) ? NoContent() : NotFound();
}