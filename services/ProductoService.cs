using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class ProductoService : IProductoService
{
    private const decimal PrecioMaximo = 99999999.99m;

    private readonly IProductoRepository _productoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProductoService(IProductoRepository productoRepository, ICategoriaRepository categoriaRepository)
    {
        _productoRepository = productoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public List<Producto> ObtenerCatalogo(int? categoriaId, string? buscar)
    {
        return _productoRepository.ObtenerCatalogo(categoriaId, buscar?.Trim());
    }

    public Producto? ObtenerDetalleCatalogo(int id)
    {
        var producto = _productoRepository.ObtenerPorId(id);
        if (producto == null || !producto.Activo || producto.Categoria is { Activa: false })
        {
            return null;
        }

        return producto;
    }

    public List<Producto> ObtenerTodos(int? categoriaId, string? buscar)
    {
        return _productoRepository.ObtenerTodos(categoriaId, buscar?.Trim());
    }

    public Producto? ObtenerPorId(int id)
    {
        return _productoRepository.ObtenerPorId(id);
    }

    public Producto Crear(Producto datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        Validar(datos);

        var producto = new Producto
        {
            Nombre = datos.Nombre.Trim(),
            Descripcion = (datos.Descripcion ?? "").Trim(),
            Precio = datos.Precio,
            Stock = datos.Stock,
            ImagenUrl = datos.ImagenUrl.Trim(),
            CategoriaId = datos.CategoriaId,
            Activo = true
        };

        _productoRepository.Agregar(producto);

        return _productoRepository.ObtenerPorId(producto.Id) ?? producto;
    }

    public Producto Actualizar(int id, Producto datos)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var producto = _productoRepository.ObtenerPorId(id)
            ?? throw new KeyNotFoundException($"No existe un producto con id {id}.");

        Validar(datos);

        producto.Nombre = datos.Nombre.Trim();
        producto.Descripcion = (datos.Descripcion ?? "").Trim();
        producto.Precio = datos.Precio;
        producto.Stock = datos.Stock;
        producto.ImagenUrl = datos.ImagenUrl.Trim();
        producto.CategoriaId = datos.CategoriaId;

        _productoRepository.Actualizar(producto);

        return _productoRepository.ObtenerPorId(id) ?? producto;
    }

    public Producto CambiarEstado(int id, bool activo)
    {
        if (_productoRepository.ObtenerPorId(id) == null)
        {
            throw new KeyNotFoundException($"No existe un producto con id {id}.");
        }

        _productoRepository.CambiarEstado(id, activo);

        return _productoRepository.ObtenerPorId(id)!;
    }

    private void Validar(Producto datos)
    {
        Validaciones.Requerido(datos.Nombre, "nombre");
        Validaciones.Longitud(datos.Nombre, "nombre", 150);
        Validaciones.Longitud(datos.Descripcion, "descripción", 1000);

        if (datos.Precio <= 0 || datos.Precio > PrecioMaximo)
        {
            throw new ArgumentException("El precio debe ser mayor que cero.");
        }

        if (decimal.Round(datos.Precio, 2) != datos.Precio)
        {
            throw new ArgumentException("El precio no puede tener más de dos decimales.");
        }

        if (datos.Stock < 0)
        {
            throw new ArgumentException("El stock no puede ser negativo.");
        }

        Validaciones.Requerido(datos.ImagenUrl, "imagenUrl");
        Validaciones.Longitud(datos.ImagenUrl, "imagenUrl", 500);
        if (!Validaciones.EsUrlValida(datos.ImagenUrl.Trim()))
        {
            throw new ArgumentException("La imagen debe ser una URL absoluta con esquema http o https.");
        }

        if (_categoriaRepository.ObtenerPorId(datos.CategoriaId) == null)
        {
            throw new ArgumentException($"No existe una categoría con id {datos.CategoriaId}.");
        }
    }
}
