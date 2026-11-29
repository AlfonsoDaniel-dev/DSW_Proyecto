using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class UsuarioPostgreSqlRepository : IUsuarioRepository
{
    private readonly PostgresContext _context;

    public UsuarioPostgreSqlRepository(PostgresContext context)
    {
        _context = context;
    }

    public Usuario? ObtenerPorId(int id)
    {
        return _context.Usuarios
            .AsNoTracking()
            .FirstOrDefault(u => u.Id == id);
    }

    public Usuario? ObtenerPorCorreo(string correo)
    {
        var correoNormalizado = (correo ?? "").Trim().ToLower();

        return _context.Usuarios
            .AsNoTracking()
            .FirstOrDefault(u => u.Correo.ToLower() == correoNormalizado);
    }

    public bool ExisteCorreo(string correo, int? excluirId = null)
    {
        var correoNormalizado = (correo ?? "").Trim().ToLower();

        return _context.Usuarios.Any(u =>
            u.Correo.ToLower() == correoNormalizado &&
            (excluirId == null || u.Id != excluirId));
    }

    public bool ExisteAdministrador()
    {
        return _context.Usuarios.Any(u => u.Rol == "Administrador");
    }

    public void Agregar(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();
    }

    public void Actualizar(Usuario usuario)
    {
        var existente = _context.Usuarios.Find(usuario.Id);
        if (existente == null)
        {
            return;
        }

        _context.Entry(existente).CurrentValues.SetValues(usuario);
        _context.SaveChanges();
    }
}
