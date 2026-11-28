using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class CarritoService : ICarritoService
{
    public const decimal CostoEnvio = 99m;
    public const decimal MinimoEnvioGratis = 999m;

    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;

    public CarritoService(ICarritoRepository carritoRepository, IProductoRepository productoRepository)
    {
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
    }

    public List<CarritoItem> ObtenerItems(int usuarioId)
    {
        return _carritoRepository.ObtenerPorUsuario(usuarioId);
    }

    public decimal CalcularSubtotal(List<CarritoItem> items)
    {
        return items.Sum(i => (i.Producto?.Precio ?? 0) * i.Cantidad);
    }

    public decimal CalcularEnvio(decimal subtotal)
    {
        if (subtotal <= 0)
        {
            return 0;
        }

        return subtotal < MinimoEnvioGratis ? CostoEnvio : 0;
    }

    public void Agregar(int usuarioId, int productoId, int cantidad)
    {
        ValidarCantidad(cantidad);

        var producto = ObtenerProductoComprable(productoId);
        var existente = _carritoRepository.ObtenerItem(usuarioId, productoId);
        var cantidadTotal = (existente?.Cantidad ?? 0) + cantidad;

        ValidarStock(producto, cantidadTotal);

        if (existente != null)
        {
            _carritoRepository.ActualizarCantidad(usuarioId, productoId, cantidadTotal);
            return;
        }

        _carritoRepository.Agregar(new CarritoItem
        {
            UsuarioId = usuarioId,
            ProductoId = productoId,
            Cantidad = cantidad
        });
    }

    public void ActualizarCantidad(int usuarioId, int productoId, int cantidad)
    {
        ValidarCantidad(cantidad);

        if (_carritoRepository.ObtenerItem(usuarioId, productoId) == null)
        {
            throw new KeyNotFoundException("El producto no está en el carrito.");
        }

        var producto = ObtenerProductoComprable(productoId);
        ValidarStock(producto, cantidad);

        _carritoRepository.ActualizarCantidad(usuarioId, productoId, cantidad);
    }

    public void Eliminar(int usuarioId, int productoId)
    {
        if (_carritoRepository.ObtenerItem(usuarioId, productoId) == null)
        {
            throw new KeyNotFoundException("El producto no está en el carrito.");
        }

        _carritoRepository.Eliminar(usuarioId, productoId);
    }

    public void Vaciar(int usuarioId)
    {
        _carritoRepository.Vaciar(usuarioId);
    }

    private Producto ObtenerProductoComprable(int productoId)
    {
        var producto = _productoRepository.ObtenerPorId(productoId)
            ?? throw new KeyNotFoundException($"No existe un producto con id {productoId}.");

        if (!producto.Activo || producto.Categoria is { Activa: false })
        {
            throw new InvalidOperationException($"El producto {producto.Nombre} no está disponible.");
        }

        return producto;
    }

    private static void ValidarCantidad(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        }
    }

    private static void ValidarStock(Producto producto, int cantidad)
    {
        if (producto.Stock <= 0)
        {
            throw new InvalidOperationException($"El producto {producto.Nombre} no tiene stock.");
        }

        if (cantidad > producto.Stock)
        {
            throw new InvalidOperationException($"Solo hay {producto.Stock} unidades disponibles de {producto.Nombre}.");
        }
    }
}
