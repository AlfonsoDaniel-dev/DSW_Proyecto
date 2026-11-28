using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface ICategoriaService
{
    public List<Categoria> ObtenerActivas();
    public List<Categoria> ObtenerTodas();
    public Categoria? ObtenerPorId(int id);
    public Categoria Crear(Categoria datos);
    public Categoria Actualizar(int id, Categoria datos);
    public Categoria CambiarEstado(int id, bool activa);
}
