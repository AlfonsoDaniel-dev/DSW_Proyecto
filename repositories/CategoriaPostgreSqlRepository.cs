using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class CategoriaPostgreSqlRepository : ICategoriaRepository
{
    private readonly PostgresContext _context;

    public CategoriaPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    public List<Categoria> ObtenerTodas(bool soloActivas)
    {
        var consulta = _context.Categorias.AsNoTracking();

        if (soloActivas)
        {
            consulta = consulta.Where(c => c.Activa);
        }

        return consulta
            .OrderBy(c => c.Nombre)
            .ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _context.Categorias
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);
    }

    public bool ExisteNombre(string nombre, int? excluirId = null)
    {
        var nombreNormalizado = (nombre ?? "").Trim().ToLower();

        return _context.Categorias.Any(c =>
            c.Nombre.ToLower() == nombreNormalizado &&
            (excluirId == null || c.Id != excluirId));
    }

    public void Agregar(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        _context.SaveChanges();
    }

    public void Actualizar(Categoria categoria)
    {
        var existente = _context.Categorias.Find(categoria.Id);
        if (existente == null)
        {
            return;
        }

        _context.Entry(existente).CurrentValues.SetValues(categoria);
        _context.SaveChanges();
    }

    public void CambiarEstado(int id, bool activa)
    {
        _context.Categorias
            .Where(c => c.Id == id)
            .ExecuteUpdate(s => s.SetProperty(c => c.Activa, activa));
    }
}
