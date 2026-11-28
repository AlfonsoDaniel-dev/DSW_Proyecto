using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface ICarritoRepository
{
    public List<CarritoItem> ObtenerPorUsuario(int usuarioId);
    public CarritoItem? ObtenerItem(int usuarioId, int productoId);
    public void Agregar(CarritoItem item);
    public void ActualizarCantidad(int usuarioId, int productoId, int cantidad);
    public void Eliminar(int usuarioId, int productoId);
    public void Vaciar(int usuarioId);
}
