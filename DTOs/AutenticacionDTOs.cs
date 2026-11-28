namespace DSW_Proyecto.DTOs;

public class RegistroDTO
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Contrasena { get; set; } = "";
    public string ConfirmarContrasena { get; set; } = "";
}

public class LoginDTO
{
    public string Correo { get; set; } = "";
    public string Contrasena { get; set; } = "";
}

public class LoginRespuestaDTO
{
    public string Token { get; set; } = "";
    public string TipoToken { get; set; } = "Bearer";
    public DateTime ExpiraEnUtc { get; set; }
    public UsuarioDTO Usuario { get; set; } = new();
}
