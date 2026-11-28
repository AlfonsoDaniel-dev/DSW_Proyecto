using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IAutenticacionService
{
    public Usuario Registrar(Usuario datos, string contrasena, string confirmarContrasena);
    public Usuario? IniciarSesion(string correo, string contrasena);
    public string GenerarToken(Usuario usuario);
}
