using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class AdminService : IAdminService
{
    private readonly IEcommerceRepository _repository;
    public AdminService(IEcommerceRepository repository) => _repository = repository;

    public ResumenAdminDto ObtenerResumen()
    {
        var pedidos = _repository.ObtenerTodos<Pedido>();
        var categorias = _repository.ObtenerTodos<Categoria>().ToDictionary(c => c.Id);
        var stockBajo = _repository.ObtenerTodos<Producto>().Where(p => p.Activo && p.Stock <= 5)
            .Select(p => ProductoService.Mapear(p, categorias.GetValueOrDefault(p.CategoriaId)?.Nombre ?? "")).ToList();
        var ventas = pedidos.Where(p => p.Estado is "Pagado" or "Enviado" or "Entregado").Sum(p => p.Total);
        return new ResumenAdminDto(pedidos.Count, ventas, stockBajo.Count, stockBajo);
    }
}