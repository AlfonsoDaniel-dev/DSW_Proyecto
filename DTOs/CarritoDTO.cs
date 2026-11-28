namespace DSW_Proyecto.DTOs;

public class CarritoDTO
{
    public List<CarritoItemDTO> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
}
