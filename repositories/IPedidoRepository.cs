using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface IPedidoRepository
{
    public List<Pedido> ObtenerPorUsuario(int usuarioId);
    public List<Pedido> ObtenerTodos(string? estado);
    public Pedido? ObtenerPorId(int id);
    public void Crear(Pedido pedido);
    public void CambiarEstado(int id, string estado, bool devolverStock);
    public int ContarPedidos();
    public decimal ObtenerVentasTotales();
}
