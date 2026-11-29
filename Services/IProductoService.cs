using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface IProductoService
{
    List<ProductoDto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false);
    ProductoDto? ObtenerPorId(int id, bool incluirInactivos = false);
    ProductoDto Agregar(ProductoGuardarDto dto);
    bool Actualizar(int id, ProductoGuardarDto dto);
    bool Eliminar(int id);
}