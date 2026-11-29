using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface IPedidoService
{
    PedidoDto Crear(int usuarioId, CrearPedidoDto dto);
    List<PedidoDto> ObtenerTodos(int usuarioId);
    PedidoDto? ObtenerPorId(int usuarioId, int id);
    bool Cancelar(int usuarioId, int id);
    List<PedidoDto> ObtenerTodosAdmin(string? estado = null);
    bool CambiarEstado(int id, CambiarEstadoPedidoDto dto);
}