using DSW_3P_EX.DTOs;
namespace DSW_3P_EX.Services;

public interface ICarritoService
{
    CarritoDto Obtener(int usuarioId);
    CarritoDto AgregarItem(int usuarioId, AgregarItemCarritoDto dto);
    CarritoDto? ActualizarItem(int usuarioId, int id, ActualizarItemCarritoDto dto);
    CarritoDto? EliminarItem(int usuarioId, int id);
}
