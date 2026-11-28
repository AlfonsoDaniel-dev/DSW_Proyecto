namespace DSW_Proyecto.DTOs;

public class CarritoItemDTO
{
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = "";
    public string ImagenUrl { get; set; } = "";
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public int StockDisponible { get; set; }
    public decimal Subtotal { get; set; }
}
