using DSW_Proyecto.models;

namespace DSW_Proyecto.services;

public interface IDireccionService
{
    public List<Direccion> ObtenerPorUsuario(int usuarioId);
    public Direccion ObtenerPorId(int id, int usuarioId);
    public Direccion Crear(int usuarioId, Direccion datos);
    public Direccion Actualizar(int id, int usuarioId, Direccion datos);
    public void Eliminar(int id, int usuarioId);
    public Direccion MarcarPredeterminada(int id, int usuarioId);
}
