using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface ICarritoService
{
    public List<CarritoItem> ObtenerItems(int usuarioId);
    public decimal CalcularSubtotal(List<CarritoItem> items);
    public decimal CalcularEnvio(decimal subtotal);
    public void Agregar(int usuarioId, int productoId, int cantidad);
    public void ActualizarCantidad(int usuarioId, int productoId, int cantidad);
    public void Eliminar(int usuarioId, int productoId);
    public void Vaciar(int usuarioId);
}
