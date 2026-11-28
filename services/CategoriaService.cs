using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public List<Categoria> ObtenerActivas()
    {
        return _categoriaRepository.ObtenerTodas(true);
    }

    public List<Categoria> ObtenerTodas()
    {
        return _categoriaRepository.ObtenerTodas(false);
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _categoriaRepository.ObtenerPorId(id);
    }

    public Categoria Crear(Categoria datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        Validar(datos);

        var nombre = datos.Nombre.Trim();
        if (_categoriaRepository.ExisteNombre(nombre))
        {
            throw new InvalidOperationException("Ya existe una categoría con ese nombre.");
        }

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = (datos.Descripcion ?? "").Trim(),
            Activa = true
        };

        _categoriaRepository.Agregar(categoria);

        return categoria;
    }

    public Categoria Actualizar(int id, Categoria datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var categoria = _categoriaRepository.ObtenerPorId(id)
            ?? throw new KeyNotFoundException($"No existe una categoría con id {id}.");

        Validar(datos);

        var nombre = datos.Nombre.Trim();
        if (_categoriaRepository.ExisteNombre(nombre, id))
        {
            throw new InvalidOperationException("Ya existe otra categoría con ese nombre.");
        }

        categoria.Nombre = nombre;
        categoria.Descripcion = (datos.Descripcion ?? "").Trim();

        _categoriaRepository.Actualizar(categoria);

        return categoria;
    }

    public Categoria CambiarEstado(int id, bool activa)
    {
        var categoria = _categoriaRepository.ObtenerPorId(id)
            ?? throw new KeyNotFoundException($"No existe una categoría con id {id}.");

        _categoriaRepository.CambiarEstado(id, activa);
        categoria.Activa = activa;

        return categoria;
    }

    private static void Validar(Categoria datos)
    {
        Validaciones.Requerido(datos.Nombre, "nombre");
        Validaciones.Longitud(datos.Nombre, "nombre", 100);
        Validaciones.Longitud(datos.Descripcion, "descripción", 500);
    }
}
