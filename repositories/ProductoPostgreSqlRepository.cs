using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class ProductoPostgreSqlRepository : IProductoRepository
{
    private readonly PostgresContext _context;

    public ProductoPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    // Catálogo público: solo productos activos de categorías activas.
    public List<Producto> ObtenerCatalogo(int? categoriaId, string? buscar)
    {
        return Filtrar(categoriaId, buscar)
            .Where(p => p.Activo && p.Categoria != null && p.Categoria.Activa)
            .OrderBy(p => p.Nombre)
            .ToList();
    }

    // Vista de administrador: todos los productos, activos o no.
    public List<Producto> ObtenerTodos(int? categoriaId, string? buscar)
    {
        return Filtrar(categoriaId, buscar)
            .OrderBy(p => p.Nombre)
            .ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .FirstOrDefault(p => p.Id == id);
    }

    public List<Producto> ObtenerConPocoStock(int stockMaximo)
    {
        return _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Activo && p.Stock <= stockMaximo)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Nombre)
            .ToList();
    }

    public void Agregar(Producto producto)
    {
        _context.Productos.Add(producto);
        _context.SaveChanges();
    }

    public void Actualizar(Producto producto)
    {
        var existente = _context.Productos.Find(producto.Id);
        if (existente == null)
        {
            return;
        }

        // SetValues copia solo columnas escalares; no toca la navegación Categoria.
        _context.Entry(existente).CurrentValues.SetValues(producto);
        _context.SaveChanges();
    }

    public void CambiarEstado(int id, bool activo)
    {
        _context.Productos
            .Where(p => p.Id == id)
            .ExecuteUpdate(s => s.SetProperty(p => p.Activo, activo));
    }

    private IQueryable<Producto> Filtrar(int? categoriaId, string? buscar)
    {
        var consulta = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .AsQueryable();

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var patron = $"%{buscar.Trim()}%";
            consulta = consulta.Where(p =>
                EF.Functions.ILike(p.Nombre, patron) ||
                EF.Functions.ILike(p.Descripcion, patron));
        }

        return consulta;
    }
}
