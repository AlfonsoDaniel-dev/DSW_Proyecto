using DSW_Proyecto.models;

namespace DSW_Proyecto.DTOs;

public class UsuarioDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public Rol Rol { get; set; }
    public DateTime FechaRegistro { get; set; }

    public static UsuarioDTO DesdeEntidad(Usuario usuario)
    {
        return new UsuarioDTO
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellidos = usuario.Apellidos,
            Correo = usuario.Correo,
            Telefono = usuario.Telefono,
            Rol = usuario.Rol,
            FechaRegistro = usuario.FechaRegistro
        };
    }
}

public class ActualizarPerfilDTO
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
}
