using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IProductoService
{
    public List<Producto> ObtenerCatalogo(int? categoriaId, string? buscar);
    public Producto? ObtenerDetalleCatalogo(int id);
    public List<Producto> ObtenerTodos(int? categoriaId, string? buscar);
    public Producto? ObtenerPorId(int id);
    public Producto Crear(Producto datos);
    public Producto Actualizar(int id, Producto datos);
    public Producto CambiarEstado(int id, bool activo);
}
