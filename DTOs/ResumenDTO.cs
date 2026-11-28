namespace DSW_Proyecto.DTOs;

public class ResumenDTO
{
    public int TotalPedidos { get; set; }
    public decimal VentasTotales { get; set; }
    public List<ProductoDTO> ProductosPocoStock { get; set; } = new();
}
