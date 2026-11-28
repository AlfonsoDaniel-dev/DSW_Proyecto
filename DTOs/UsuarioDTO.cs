namespace DSW_Proyecto.DTOs;

public class UsuarioDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
}
