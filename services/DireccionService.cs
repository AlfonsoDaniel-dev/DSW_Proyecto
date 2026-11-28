using System.Text.RegularExpressions;
using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _direccionRepository;

    public DireccionService(IDireccionRepository direccionRepository)
    {
        _direccionRepository = direccionRepository;
    }

    public List<Direccion> ObtenerPorUsuario(int usuarioId)
    {
        return _direccionRepository.ObtenerPorUsuario(usuarioId);
    }

    public Direccion ObtenerPorId(int id, int usuarioId)
    {
        return _direccionRepository.ObtenerPorId(id, usuarioId)
            ?? throw new KeyNotFoundException($"No existe una dirección con id {id}.");
    }

    public Direccion Crear(int usuarioId, Direccion datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        Validar(datos);

        var esLaPrimera = !_direccionRepository.TieneDirecciones(usuarioId);

        var direccion = new Direccion
        {
            UsuarioId = usuarioId,
            EsPredeterminada = false
        };
        CopiarDatos(datos, direccion);

        _direccionRepository.Agregar(direccion);

        if (esLaPrimera || datos.EsPredeterminada)
        {
            _direccionRepository.MarcarPredeterminada(direccion.Id, usuarioId);
            direccion.EsPredeterminada = true;
        }

        return direccion;
    }

    public Direccion Actualizar(int id, int usuarioId, Direccion datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var direccion = ObtenerPorId(id, usuarioId);

        Validar(datos);
        CopiarDatos(datos, direccion);

        _direccionRepository.Actualizar(direccion);

        if (datos.EsPredeterminada && !direccion.EsPredeterminada)
        {
            _direccionRepository.MarcarPredeterminada(id, usuarioId);
            direccion.EsPredeterminada = true;
        }

        return direccion;
    }

    public void Eliminar(int id, int usuarioId)
    {
        var direccion = ObtenerPorId(id, usuarioId);

        _direccionRepository.Eliminar(id, usuarioId);

        if (direccion.EsPredeterminada)
        {
            var siguiente = _direccionRepository.ObtenerPorUsuario(usuarioId).FirstOrDefault();
            if (siguiente != null)
            {
                _direccionRepository.MarcarPredeterminada(siguiente.Id, usuarioId);
            }
        }
    }

    public Direccion MarcarPredeterminada(int id, int usuarioId)
    {
        var direccion = ObtenerPorId(id, usuarioId);

        _direccionRepository.MarcarPredeterminada(id, usuarioId);
        direccion.EsPredeterminada = true;

        return direccion;
    }

    private static void CopiarDatos(Direccion origen, Direccion destino)
    {
        destino.Calle = origen.Calle.Trim();
        destino.Numero = origen.Numero.Trim();
        destino.Colonia = origen.Colonia.Trim();
        destino.Ciudad = origen.Ciudad.Trim();
        destino.Estado = origen.Estado.Trim();
        destino.CodigoPostal = origen.CodigoPostal.Trim();
        destino.Referencias = string.IsNullOrWhiteSpace(origen.Referencias) ? null : origen.Referencias.Trim();
    }

    private static void Validar(Direccion datos)
    {
        Validaciones.Requerido(datos.Calle, "calle");
        Validaciones.Longitud(datos.Calle, "calle", 150);
        Validaciones.Requerido(datos.Numero, "número");
        Validaciones.Longitud(datos.Numero, "número", 20);
        Validaciones.Requerido(datos.Colonia, "colonia");
        Validaciones.Longitud(datos.Colonia, "colonia", 100);
        Validaciones.Requerido(datos.Ciudad, "ciudad");
        Validaciones.Longitud(datos.Ciudad, "ciudad", 100);
        Validaciones.Requerido(datos.Estado, "estado");
        Validaciones.Longitud(datos.Estado, "estado", 100);
        Validaciones.Requerido(datos.CodigoPostal, "código postal");
        Validaciones.Longitud(datos.Referencias, "referencias", 300);

        if (!Regex.IsMatch(datos.CodigoPostal.Trim(), @"^[0-9]{5}$"))
        {
            throw new ArgumentException("El código postal debe tener 5 dígitos.");
        }
    }
}
