using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IPedidoService
{
    public Pedido Confirmar(int usuarioId, int direccionId, string metodoPago);
    public List<Pedido> ObtenerPorUsuario(int usuarioId);
    public Pedido ObtenerDetalle(int id, int usuarioId);
    public Pedido Cancelar(int id, int usuarioId);
    public List<Pedido> ObtenerTodos(string? estado);
    public Pedido ObtenerPorId(int id);
    public Pedido CambiarEstado(int id, string nuevoEstado);
}
