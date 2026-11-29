using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;
    public ProductosController(IProductoService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductoDto>), 200)]
    public IActionResult ObtenerTodos([FromQuery] int? categoriaId = null,
        [FromQuery] string? buscar = null, [FromQuery] bool incluirInactivos = false)
    {
        if (incluirInactivos && User.Identity?.IsAuthenticated != true) return Challenge();
        if (incluirInactivos && !User.IsInRole("Administrador")) return Forbid();
        return Ok(_service.ObtenerTodos(categoriaId, buscar, incluirInactivos));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id, [FromQuery] bool incluirInactivos = false)
    {
        if (incluirInactivos && User.Identity?.IsAuthenticated != true) return Challenge();
        if (incluirInactivos && !User.IsInRole("Administrador")) return Forbid();
        var producto = _service.ObtenerPorId(id, incluirInactivos);
        return producto == null ? NotFound() : Ok(producto);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ProducesResponseType(typeof(ProductoDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult Agregar(ProductoGuardarDto dto)
    {
        var p = _service.Agregar(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = p.Id, incluirInactivos = !p.Activo }, p);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public IActionResult Actualizar(int id, ProductoGuardarDto dto) =>
        _service.Actualizar(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id) => _service.Eliminar(id) ? NoContent() : NotFound();
}