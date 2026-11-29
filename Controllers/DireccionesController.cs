using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Services;
namespace DSW_3P_EX.Controllers;

[ApiController]
[Route("api/direcciones")]
[Authorize(Roles = "Cliente")]
public class DireccionesController : ApiControllerBase
{
    private readonly IDireccionService _service;
    public DireccionesController(IDireccionService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(List<DireccionDto>), 200)]
    public IActionResult ObtenerTodos() => Ok(_service.ObtenerTodos(UsuarioId));

    [HttpPost]
    [ProducesResponseType(typeof(DireccionDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar(DireccionGuardarDto dto) => StatusCode(201, _service.Agregar(UsuarioId, dto));

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public IActionResult Actualizar(int id, DireccionGuardarDto dto) =>
        _service.Actualizar(UsuarioId, id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id) => _service.Eliminar(UsuarioId, id) ? NoContent() : NotFound();
}