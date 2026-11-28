using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class ResumenService : IResumenService
{
    public const int StockBajo = 5;

    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProductoRepository _productoRepository;

    public ResumenService(IPedidoRepository pedidoRepository, IProductoRepository productoRepository)
    {
        _pedidoRepository = pedidoRepository;
        _productoRepository = productoRepository;
    }

    public int ObtenerTotalPedidos()
    {
        return _pedidoRepository.ContarPedidos();
    }

    public decimal ObtenerVentasTotales()
    {
        return _pedidoRepository.ObtenerVentasTotales();
    }

    public List<Producto> ObtenerProductosPocoStock()
    {
        return _productoRepository.ObtenerConPocoStock(StockBajo);
    }
}
