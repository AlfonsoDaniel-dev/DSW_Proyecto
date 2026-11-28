using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.data;

public class PostgresContext : DbContext
{
    public PostgresContext(DbContextOptions<PostgresContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<CarritoItem> CarritoItems => Set<CarritoItem>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoDetalle> PedidoDetalles => Set<PedidoDetalle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Apellidos).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Correo).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Telefono).HasMaxLength(20).IsRequired();
            entity.Property(u => u.ContrasenaHash).HasMaxLength(500).IsRequired();
            entity.Property(u => u.Rol).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Descripcion).HasMaxLength(500);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Descripcion).HasMaxLength(1000);
            entity.Property(p => p.ImagenUrl).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<Direccion>(entity =>
        {
            entity.ToTable("Direcciones");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Calle).HasMaxLength(150).IsRequired();
            entity.Property(d => d.Numero).HasMaxLength(20).IsRequired();
            entity.Property(d => d.Colonia).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Ciudad).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Estado).HasMaxLength(100).IsRequired();
            entity.Property(d => d.CodigoPostal).HasMaxLength(10).IsRequired();
            entity.Property(d => d.Referencias).HasMaxLength(300);
        });

        modelBuilder.Entity<CarritoItem>(entity =>
        {
            entity.ToTable("CarritoItems");
            entity.HasKey(ci => ci.Id);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Estado).HasMaxLength(20).IsRequired();
            entity.Property(p => p.MetodoPago).HasMaxLength(20).IsRequired();
            entity.Property(p => p.DireccionEnvio).HasMaxLength(600).IsRequired();
        });

        modelBuilder.Entity<PedidoDetalle>(entity =>
        {
            entity.ToTable("PedidoDetalles");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.NombreProducto).HasMaxLength(150).IsRequired();
        });
    }
}
