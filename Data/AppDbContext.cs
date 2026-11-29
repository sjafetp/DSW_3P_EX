using Microsoft.EntityFrameworkCore;
using DSW_3P_EX.Models;
namespace DSW_3P_EX.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<DetalleCarrito> DetallesCarrito => Set<DetalleCarrito>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigurarModelo(modelBuilder);
    }

    // Se reutilizara en PostgreSqlDbContext.
    public static void ConfigurarModelo(ModelBuilder m)
    {
        m.Entity<Usuario>().ToTable("Usuarios");
        m.Entity<Categoria>().ToTable("Categorias");
        m.Entity<Producto>().ToTable("Productos");
        m.Entity<Direccion>().ToTable("Direcciones");
        m.Entity<Carrito>().ToTable("Carritos");
        m.Entity<DetalleCarrito>().ToTable("DetallesCarrito");
        m.Entity<Pedido>().ToTable("Pedidos");
        m.Entity<DetallePedido>().ToTable("DetallesPedido");

        m.Entity<Usuario>().Property(u => u.Email).HasMaxLength(254);
        m.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        m.Entity<Carrito>().HasIndex(c => c.UsuarioId).IsUnique();
        m.Entity<DetalleCarrito>().HasIndex(d => new { d.CarritoId, d.ProductoId }).IsUnique();
        m.Entity<Pedido>().Property(p => p.Folio).HasMaxLength(64);
        m.Entity<Pedido>().HasIndex(p => p.Folio).IsUnique();

        m.Entity<Producto>().Property(p => p.Precio).HasPrecision(18, 2);
        m.Entity<Pedido>().Property(p => p.Subtotal).HasPrecision(18, 2);
        m.Entity<Pedido>().Property(p => p.CostoEnvio).HasPrecision(18, 2);
        m.Entity<Pedido>().Property(p => p.Total).HasPrecision(18, 2);
        m.Entity<DetallePedido>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
        m.Entity<DetallePedido>().Property(d => d.Subtotal).HasPrecision(18, 2);

        m.Entity<Producto>().HasOne<Categoria>().WithMany().HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<Direccion>().HasOne<Usuario>().WithMany().HasForeignKey(d => d.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<Carrito>().HasOne<Usuario>().WithOne().HasForeignKey<Carrito>(c => c.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<DetalleCarrito>().HasOne<Carrito>().WithMany().HasForeignKey(d => d.CarritoId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<DetalleCarrito>().HasOne<Producto>().WithMany().HasForeignKey(d => d.ProductoId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<Pedido>().HasOne<Usuario>().WithMany().HasForeignKey(p => p.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<Pedido>().HasOne<Direccion>().WithMany().HasForeignKey(p => p.DireccionId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<DetallePedido>().HasOne<Pedido>().WithMany().HasForeignKey(d => d.PedidoId).OnDelete(DeleteBehavior.Restrict);
        m.Entity<DetallePedido>().HasOne<Producto>().WithMany().HasForeignKey(d => d.ProductoId).OnDelete(DeleteBehavior.Restrict);
    }
}