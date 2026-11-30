using Microsoft.EntityFrameworkCore;
using DSW_3P_EX.Models;

namespace DSW_3P_EX.Data;

public class PostgreSqlDbContext : DbContext
{
    public PostgreSqlDbContext(
        DbContextOptions<PostgreSqlDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<Direccion> Direcciones => Set<Direccion>();

    public DbSet<Carrito> Carritos => Set<Carrito>();

    public DbSet<DetalleCarrito> DetallesCarrito
        => Set<DetalleCarrito>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<DetallePedido> DetallesPedido
        => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        AppDbContext.ConfigurarModelo(modelBuilder);
    }
}