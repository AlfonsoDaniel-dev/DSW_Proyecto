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
            entity.HasIndex(u => u.Correo).IsUnique();
            entity.Property(u => u.Telefono).HasMaxLength(20).IsRequired();
            entity.Property(u => u.ContrasenaHash).HasMaxLength(500).IsRequired();
            entity.Property(u => u.Rol).HasConversion<string>().HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).HasMaxLength(100).IsRequired();
            entity.HasIndex(c => c.Nombre).IsUnique();
            entity.Property(c => c.Descripcion).HasMaxLength(500);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Descripcion).HasMaxLength(1000);
            entity.Property(p => p.Precio).HasPrecision(10, 2);
            entity.Property(p => p.ImagenUrl).HasMaxLength(500).IsRequired();
            entity.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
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
            entity.HasOne(d => d.Usuario)
                .WithMany(u => u.Direcciones)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CarritoItem>(entity =>
        {
            entity.ToTable("CarritoItems");
            entity.HasKey(ci => ci.Id);
            entity.HasIndex(ci => new { ci.UsuarioId, ci.ProductoId }).IsUnique();
            entity.HasOne(ci => ci.Usuario)
                .WithMany(u => u.CarritoItems)
                .HasForeignKey(ci => ci.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(ci => ci.Producto)
                .WithMany()
                .HasForeignKey(ci => ci.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Estado).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(p => p.MetodoPago).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(p => p.DireccionEnvio).HasMaxLength(600).IsRequired();
            entity.Property(p => p.Subtotal).HasPrecision(10, 2);
            entity.Property(p => p.CostoEnvio).HasPrecision(10, 2);
            entity.Property(p => p.Total).HasPrecision(10, 2);
            entity.HasIndex(p => p.Estado);
            entity.HasOne(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PedidoDetalle>(entity =>
        {
            entity.ToTable("PedidoDetalles");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.NombreProducto).HasMaxLength(150).IsRequired();
            entity.Property(d => d.PrecioUnitario).HasPrecision(10, 2);
            entity.Property(d => d.Subtotal).HasPrecision(10, 2);
            entity.HasOne(d => d.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Electrónica", Descripcion = "Dispositivos y accesorios electrónicos", Activa = true },
            new Categoria { Id = 2, Nombre = "Ropa", Descripcion = "Prendas de vestir y accesorios", Activa = true },
            new Categoria { Id = 3, Nombre = "Hogar", Descripcion = "Artículos para el hogar", Activa = true }
        );

        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Audífonos inalámbricos", Descripcion = "Audífonos Bluetooth con cancelación de ruido", Precio = 1299.00m, Stock = 15, ImagenUrl = "https://picsum.photos/seed/audifonos/600/600", Activo = true, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Cargador USB-C 30W", Descripcion = "Cargador rápido compatible con la mayoría de teléfonos", Precio = 349.00m, Stock = 40, ImagenUrl = "https://picsum.photos/seed/cargador/600/600", Activo = true, CategoriaId = 1 },
            new Producto { Id = 3, Nombre = "Teclado mecánico", Descripcion = "Teclado mecánico con switches rojos", Precio = 899.00m, Stock = 4, ImagenUrl = "https://picsum.photos/seed/teclado/600/600", Activo = true, CategoriaId = 1 },
            new Producto { Id = 4, Nombre = "Playera básica", Descripcion = "Playera de algodón 100%", Precio = 199.00m, Stock = 60, ImagenUrl = "https://picsum.photos/seed/playera/600/600", Activo = true, CategoriaId = 2 },
            new Producto { Id = 5, Nombre = "Sudadera con capucha", Descripcion = "Sudadera de felpa unisex", Precio = 549.00m, Stock = 3, ImagenUrl = "https://picsum.photos/seed/sudadera/600/600", Activo = true, CategoriaId = 2 },
            new Producto { Id = 6, Nombre = "Juego de sartenes", Descripcion = "Set de 3 sartenes antiadherentes", Precio = 1099.00m, Stock = 10, ImagenUrl = "https://picsum.photos/seed/sartenes/600/600", Activo = true, CategoriaId = 3 },
            new Producto { Id = 7, Nombre = "Lámpara de escritorio", Descripcion = "Lámpara LED con brillo ajustable", Precio = 429.00m, Stock = 0, ImagenUrl = "https://picsum.photos/seed/lampara/600/600", Activo = true, CategoriaId = 3 }
        );
    }
}
