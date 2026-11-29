using DSW_3P_EX.Models;
namespace DSW_3P_EX.Data;

public class EcommerceJsonData
{
    public List<Usuario> Usuarios { get; set; } = new();
    public List<Categoria> Categorias { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
    public List<Direccion> Direcciones { get; set; } = new();
    public List<Carrito> Carritos { get; set; } = new();
    public List<DetalleCarrito> DetallesCarrito { get; set; } = new();
    public List<Pedido> Pedidos { get; set; } = new();
    public List<DetallePedido> DetallesPedido { get; set; } = new();
    public Dictionary<string, int> UltimosIds { get; set; } = new();
}