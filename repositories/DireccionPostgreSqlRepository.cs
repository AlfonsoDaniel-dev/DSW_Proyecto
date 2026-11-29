using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class DireccionPostgreSqlRepository : IDireccionRepository
{
    private readonly PostgresContext _context;

    public DireccionPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    // La predeterminada va primero; DireccionService usa FirstOrDefault() para elegir la siguiente.
    public List<Direccion> ObtenerPorUsuario(int usuarioId)
    {
        return _context.Direcciones
            .AsNoTracking()
            .Where(d => d.UsuarioId == usuarioId)
            .OrderByDescending(d => d.EsPredeterminada)
            .ThenBy(d => d.Id)
            .ToList();
    }

    public Direccion? ObtenerPorId(int id, int usuarioId)
    {
        return _context.Direcciones
            .AsNoTracking()
            .FirstOrDefault(d => d.Id == id && d.UsuarioId == usuarioId);
    }

    public bool TieneDirecciones(int usuarioId)
    {
        return _context.Direcciones.Any(d => d.UsuarioId == usuarioId);
    }

    public void Agregar(Direccion direccion)
    {
        _context.Direcciones.Add(direccion);
        _context.SaveChanges();
    }

    public void Actualizar(Direccion direccion)
    {
        var existente = _context.Direcciones
            .FirstOrDefault(d => d.Id == direccion.Id && d.UsuarioId == direccion.UsuarioId);
        if (existente == null)
        {
            return;
        }

        _context.Entry(existente).CurrentValues.SetValues(direccion);
        _context.SaveChanges();
    }

    public void Eliminar(int id, int usuarioId)
    {
        _context.Direcciones
            .Where(d => d.Id == id && d.UsuarioId == usuarioId)
            .ExecuteDelete();
    }

    // Deja exactamente una dirección predeterminada por usuario.
    public void MarcarPredeterminada(int id, int usuarioId)
    {
        using var transaccion = _context.Database.BeginTransaction();

        _context.Direcciones
            .Where(d => d.UsuarioId == usuarioId)
            .ExecuteUpdate(s => s.SetProperty(d => d.EsPredeterminada, d => d.Id == id));

        transaccion.Commit();
    }
}
