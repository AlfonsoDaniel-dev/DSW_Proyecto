namespace DSW_Proyecto.DTOs;

public class PedidoDTO
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "";
    public string MetodoPago { get; set; } = "";
    public string DireccionEnvio { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public List<PedidoDetalleDTO> Detalles { get; set; } = new();
}
