using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface IDireccionService
{
    List<DireccionDto> ObtenerTodos(int usuarioId);
    DireccionDto Agregar(int usuarioId, DireccionGuardarDto dto);
    bool Actualizar(int usuarioId, int id, DireccionGuardarDto dto);
    bool Eliminar(int usuarioId, int id);
}