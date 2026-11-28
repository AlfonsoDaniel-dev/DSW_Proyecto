using DSW_Proyecto.data;
using DSW_Proyecto.models;
using Microsoft.EntityFrameworkCore;

namespace DSW_Proyecto.repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly PostgresContext _context;

    public UsuarioRepository(PostgresContext context)
    {
        _context = context;
    }

    public Usuario? ObtenerPorId(int id)
    {
        return _context.Usuarios.AsNoTracking().FirstOrDefault(u => u.Id == id);
    }

    public Usuario? ObtenerPorCorreo(string correo)
    {
        return _context.Usuarios.AsNoTracking().FirstOrDefault(u => u.Correo == correo);
    }

    public bool ExisteCorreo(string correo, int? excluirId = null)
    {
        return _context.Usuarios.Any(u => u.Correo == correo && (excluirId == null || u.Id != excluirId));
    }

    public bool ExisteAdministrador()
    {
        return _context.Usuarios.Any(u => u.Rol == Rol.Administrador);
    }

    public void Agregar(Usuario usuario)
    {
        usuario.Id = 0;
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

        existente.Nombre = usuario.Nombre;
        existente.Apellidos = usuario.Apellidos;
        existente.Correo = usuario.Correo;
        existente.Telefono = usuario.Telefono;
        existente.ContrasenaHash = usuario.ContrasenaHash;

        _context.SaveChanges();
    }
}
