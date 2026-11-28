using DSW_Proyecto.DTOs;

namespace DSW_Proyecto.services;

public interface IUsuarioService
{
    public UsuarioDTO ObtenerPerfil(int usuarioId);
    public UsuarioDTO ActualizarPerfil(int usuarioId, ActualizarPerfilDTO datos);
}
