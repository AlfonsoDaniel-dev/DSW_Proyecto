using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IResumenService
{
    public int ObtenerTotalPedidos();
    public decimal ObtenerVentasTotales();
    public List<Producto> ObtenerProductosPocoStock();
}
