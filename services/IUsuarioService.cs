using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IUsuarioService
{
    public Usuario ObtenerPerfil(int usuarioId);
    public Usuario ActualizarPerfil(int usuarioId, Usuario datos);
}
