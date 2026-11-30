using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class CarritoPostgreSqlRepository : ICarritoRepository
{
    private readonly PostgresContext _context;

    public CarritoPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    // Incluye Producto y su Categoria: PedidoService los necesita para validar disponibilidad y stock.
    public List<CarritoItem> ObtenerPorUsuario(int usuarioId)
    {
        return _context.CarritoItems
            .AsNoTracking()
            .Include(ci => ci.Producto)
                .ThenInclude(p => p!.Categoria)
            .Where(ci => ci.UsuarioId == usuarioId)
            .OrderBy(ci => ci.Id)
            .ToList();
    }

    public CarritoItem? ObtenerItem(int usuarioId, int productoId)
    {
        return _context.CarritoItems
            .AsNoTracking()
            .Include(ci => ci.Producto)
                .ThenInclude(p => p!.Categoria)
            .FirstOrDefault(ci => ci.UsuarioId == usuarioId && ci.ProductoId == productoId);
    }

    public void Agregar(CarritoItem item)
    {
        _context.CarritoItems.Add(item);
        _context.SaveChanges();
    }

    public void ActualizarCantidad(int usuarioId, int productoId, int cantidad)
    {
        _context.CarritoItems
            .Where(ci => ci.UsuarioId == usuarioId && ci.ProductoId == productoId)
            .ExecuteUpdate(s => s.SetProperty(ci => ci.Cantidad, cantidad));
    }

    public void Eliminar(int usuarioId, int productoId)
    {
        _context.CarritoItems
            .Where(ci => ci.UsuarioId == usuarioId && ci.ProductoId == productoId)
            .ExecuteDelete();
    }

    public void Vaciar(int usuarioId)
    {
        _context.CarritoItems
            .Where(ci => ci.UsuarioId == usuarioId)
            .ExecuteDelete();
    }
}
