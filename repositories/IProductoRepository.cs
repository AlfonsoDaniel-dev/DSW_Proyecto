using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface IProductoRepository
{
    public List<Producto> ObtenerCatalogo(int? categoriaId, string? buscar);
    public List<Producto> ObtenerTodos(int? categoriaId, string? buscar);
    public Producto? ObtenerPorId(int id);
    public List<Producto> ObtenerConPocoStock(int stockMaximo);
    public void Agregar(Producto producto);
    public void Actualizar(Producto producto);
    public void CambiarEstado(int id, bool activo);
}
