using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface ICategoriaService
{
    List<CategoriaDto> ObtenerTodos(bool incluirInactivas = false);
    CategoriaDto Agregar(CategoriaGuardarDto dto);
    bool Actualizar(int id, CategoriaGuardarDto dto);
    bool Eliminar(int id);
}