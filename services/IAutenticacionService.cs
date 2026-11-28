using DSW_Proyecto.DTOs;

namespace DSW_Proyecto.services;

public interface IAutenticacionService
{
    public UsuarioDTO Registrar(RegistroDTO registro);
    public LoginRespuestaDTO? IniciarSesion(LoginDTO login);
}
