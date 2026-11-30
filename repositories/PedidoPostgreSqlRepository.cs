using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class PedidoPostgreSqlRepository : IPedidoRepository
{
    private readonly PostgresContext _context;

    public PedidoPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    public List<Pedido> ObtenerPorUsuario(int usuarioId)
    {
        return _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.Fecha)
            .ToList();
    }

    public List<Pedido> ObtenerTodos(string? estado)
    {
        var consulta = _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            consulta = consulta.Where(p => p.Estado == estado);
        }

        return consulta
            .OrderByDescending(p => p.Fecha)
            .ToList();
    }

    public Pedido? ObtenerPorId(int id)
    {
        return _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .Include(p => p.Usuario)
            .FirstOrDefault(p => p.Id == id);
    }

    // Guarda el pedido con sus detalles, descuenta stock y vacía el carrito en una sola transacción.
    // Si algún producto no tiene stock suficiente al momento de confirmar, no se guarda nada.
    public void Crear(Pedido pedido)
    {
        using var transaccion = _context.Database.BeginTransaction();

        foreach (var detalle in pedido.Detalles)
        {
            var actualizados = _context.Productos
                .Where(p => p.Id == detalle.ProductoId && p.Stock >= detalle.Cantidad)
                .ExecuteUpdate(s => s.SetProperty(p => p.Stock, p => p.Stock - detalle.Cantidad));

            if (actualizados == 0)
            {
                throw new InvalidOperationException($"No hay stock suficiente de {detalle.NombreProducto}.");
            }
        }

        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        _context.CarritoItems
            .Where(ci => ci.UsuarioId == pedido.UsuarioId)
            .ExecuteDelete();

        transaccion.Commit();
    }

    public void CambiarEstado(int id, string estado, bool devolverStock)
    {
        using var transaccion = _context.Database.BeginTransaction();

        var actualizados = _context.Pedidos
            .Where(p => p.Id == id)
            .ExecuteUpdate(s => s.SetProperty(p => p.Estado, estado));

        if (actualizados == 0)
        {
            return;
        }

        if (devolverStock)
        {
            var detalles = _context.PedidoDetalles
                .AsNoTracking()
                .Where(d => d.PedidoId == id)
                .ToList();

            foreach (var detalle in detalles)
            {
                _context.Productos
                    .Where(p => p.Id == detalle.ProductoId)
                    .ExecuteUpdate(s => s.SetProperty(p => p.Stock, p => p.Stock + detalle.Cantidad));
            }
        }

        transaccion.Commit();
    }

    public int ContarPedidos()
    {
        return _context.Pedidos.Count();
    }

    // Los pedidos cancelados no cuentan como venta.
    public decimal ObtenerVentasTotales()
    {
        return _context.Pedidos
            .Where(p => p.Estado != "Cancelado")
            .Sum(p => p.Total);
    }
}
