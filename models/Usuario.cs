namespace DSW_Proyecto.models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string ContrasenaHash { get; set; } = "";
    public string Rol { get; set; } = "Cliente";
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public List<Direccion> Direcciones { get; set; } = new();
    public List<CarritoItem> CarritoItems { get; set; } = new();
    public List<Pedido> Pedidos { get; set; } = new();
}
