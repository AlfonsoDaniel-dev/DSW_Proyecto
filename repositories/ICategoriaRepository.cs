using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface ICategoriaRepository
{
    public List<Categoria> ObtenerTodas(bool soloActivas);
    public Categoria? ObtenerPorId(int id);
    public bool ExisteNombre(string nombre, int? excluirId = null);
    public void Agregar(Categoria categoria);
    public void Actualizar(Categoria categoria);
    public void CambiarEstado(int id, bool activa);
}
