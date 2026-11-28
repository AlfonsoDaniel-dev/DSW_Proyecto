namespace DSW_Proyecto.models;

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public MetodoPago MetodoPago { get; set; }
    public string DireccionEnvio { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }

    public Usuario? Usuario { get; set; }
    public List<PedidoDetalle> Detalles { get; set; } = new();
}
