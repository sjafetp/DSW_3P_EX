using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;
    public CategoriasController(ICategoriaService service) => _service = service;

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoriaDto>), 200)]
    public IActionResult ObtenerTodos([FromQuery] bool incluirInactivos = false)
    {
        if (incluirInactivos && User.Identity?.IsAuthenticated != true) return Challenge();
        if (incluirInactivos && !User.IsInRole("Administrador")) return Forbid();
        return Ok(_service.ObtenerTodos(incluirInactivos));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar(CategoriaGuardarDto dto) => StatusCode(201, _service.Agregar(dto));

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public IActionResult Actualizar(int id, CategoriaGuardarDto dto) =>
        _service.Actualizar(id, dto) ? NoContent() : NotFound();

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id) => _service.Eliminar(id) ? NoContent() : NotFound();
}