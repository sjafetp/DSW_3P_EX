using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/carrito")]
[Authorize(Roles = "Cliente")]
public class CarritoController : ApiControllerBase
{
    private readonly ICarritoService _service;
    public CarritoController(ICarritoService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(CarritoDto), 200)]
    [ProducesResponseType(409)]
    public IActionResult Obtener() => Ok(_service.Obtener(UsuarioId));

    [HttpPost("items")]
    [ProducesResponseType(typeof(CarritoDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult AgregarItem(AgregarItemCarritoDto dto) => Ok(_service.AgregarItem(UsuarioId, dto));

    [HttpPut("items/{id:int}")]
    [ProducesResponseType(typeof(CarritoDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public IActionResult ActualizarItem(int id, ActualizarItemCarritoDto dto)
    {
        var carrito = _service.ActualizarItem(UsuarioId, id, dto);
        return carrito == null ? NotFound() : Ok(carrito);
    }

    [HttpDelete("items/{id:int}")]
    [ProducesResponseType(typeof(CarritoDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult EliminarItem(int id)
    {
        var carrito = _service.EliminarItem(UsuarioId, id);
        return carrito == null ? NotFound() : Ok(carrito);
    }
}