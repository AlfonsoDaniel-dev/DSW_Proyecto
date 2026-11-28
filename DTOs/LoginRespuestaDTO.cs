namespace DSW_Proyecto.DTOs;

public class LoginRespuestaDTO
{
    public string Token { get; set; } = "";
    public UsuarioDTO Usuario { get; set; } = new();
}
