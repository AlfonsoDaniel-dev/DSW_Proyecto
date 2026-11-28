using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface IDireccionRepository
{
    public List<Direccion> ObtenerPorUsuario(int usuarioId);
    public Direccion? ObtenerPorId(int id, int usuarioId);
    public bool TieneDirecciones(int usuarioId);
    public void Agregar(Direccion direccion);
    public void Actualizar(Direccion direccion);
    public void Eliminar(int id, int usuarioId);
    public void MarcarPredeterminada(int id, int usuarioId);
}
