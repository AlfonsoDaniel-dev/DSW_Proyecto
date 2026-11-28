using DSW_Proyecto.models;

namespace DSW_Proyecto.repositories;

public interface IUsuarioRepository
{
    public Usuario? ObtenerPorId(int id);
    public Usuario? ObtenerPorCorreo(string correo);
    public bool ExisteCorreo(string correo, int? excluirId = null);
    public bool ExisteAdministrador();
    public void Agregar(Usuario usuario);
    public void Actualizar(Usuario usuario);
}
