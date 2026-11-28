using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public Usuario ObtenerPerfil(int usuarioId)
    {
        return _usuarioRepository.ObtenerPorId(usuarioId)
            ?? throw new KeyNotFoundException("El usuario no existe.");
    }

    public Usuario ActualizarPerfil(int usuarioId, Usuario datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var usuario = ObtenerPerfil(usuarioId);
        var correo = Validaciones.NormalizarCorreo(datos.Correo);

        Validaciones.Requerido(datos.Nombre, "nombre");
        Validaciones.Longitud(datos.Nombre, "nombre", 100);
        Validaciones.Requerido(datos.Apellidos, "apellidos");
        Validaciones.Longitud(datos.Apellidos, "apellidos", 150);
        Validaciones.Correo(correo);
        Validaciones.Telefono(datos.Telefono);

        if (_usuarioRepository.ExisteCorreo(correo, usuarioId))
        {
            throw new InvalidOperationException("Ya existe otra cuenta registrada con ese correo.");
        }

        usuario.Nombre = datos.Nombre.Trim();
        usuario.Apellidos = datos.Apellidos.Trim();
        usuario.Correo = correo;
        usuario.Telefono = datos.Telefono.Trim();

        _usuarioRepository.Actualizar(usuario);

        return usuario;
    }
}
