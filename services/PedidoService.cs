using DSW_Proyecto.models;
using DSW_Proyecto.repositories;

namespace DSW_Proyecto.services;

public class PedidoService : IPedidoService
{
    private static readonly string[] Estados = { "Pendiente", "Pagado", "Enviado", "Entregado", "Cancelado" };
    private static readonly string[] MetodosPago = { "Tarjeta", "Transferencia", "ContraEntrega" };

    private static readonly Dictionary<string, string[]> Transiciones = new()
    {
        ["Pendiente"] = new[] { "Pagado", "Cancelado" },
        ["Pagado"] = new[] { "Enviado", "Cancelado" },
        ["Enviado"] = new[] { "Entregado", "Cancelado" },
        ["Entregado"] = Array.Empty<string>(),
        ["Cancelado"] = Array.Empty<string>()
    };

    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly IDireccionRepository _direccionRepository;
    private readonly ICarritoService _carritoService;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarritoRepository carritoRepository,
        IDireccionRepository direccionRepository,
        ICarritoService carritoService)
    {
        _pedidoRepository = pedidoRepository;
        _carritoRepository = carritoRepository;
        _direccionRepository = direccionRepository;
        _carritoService = carritoService;
    }

    public Pedido Confirmar(int usuarioId, int direccionId, string metodoPago)
    {
        var metodo = Normalizar(metodoPago, MetodosPago)
            ?? throw new ArgumentException("El método de pago debe ser Tarjeta, Transferencia o ContraEntrega.");

        var direccion = _direccionRepository.ObtenerPorId(direccionId, usuarioId)
            ?? throw new KeyNotFoundException($"No existe una dirección con id {direccionId}.");

        var items = _carritoRepository.ObtenerPorUsuario(usuarioId);
        if (items.Count == 0)
        {
            throw new InvalidOperationException("El carrito está vacío.");
        }

        var detalles = new List<PedidoDetalle>();
        foreach (var item in items)
        {
            var producto = item.Producto
                ?? throw new InvalidOperationException($"El producto con id {item.ProductoId} ya no existe.");

            if (!producto.Activo || producto.Categoria is { Activa: false })
            {
                throw new InvalidOperationException($"El producto {producto.Nombre} ya no está disponible.");
            }

            if (item.Cantidad > producto.Stock)
            {
                throw new InvalidOperationException($"Solo hay {producto.Stock} unidades disponibles de {producto.Nombre}.");
            }

            detalles.Add(new PedidoDetalle
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                PrecioUnitario = producto.Precio,
                Cantidad = item.Cantidad,
                Subtotal = producto.Precio * item.Cantidad
            });
        }

        var subtotal = detalles.Sum(d => d.Subtotal);
        var envio = _carritoService.CalcularEnvio(subtotal);

        var pedido = new Pedido
        {
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow,
            Estado = "Pendiente",
            MetodoPago = metodo,
            DireccionEnvio = FormatearDireccion(direccion),
            Subtotal = subtotal,
            CostoEnvio = envio,
            Total = subtotal + envio,
            Detalles = detalles
        };

        _pedidoRepository.Crear(pedido);

        return pedido;
    }

    public List<Pedido> ObtenerPorUsuario(int usuarioId)
    {
        return _pedidoRepository.ObtenerPorUsuario(usuarioId);
    }

    public Pedido ObtenerDetalle(int id, int usuarioId)
    {
        var pedido = _pedidoRepository.ObtenerPorId(id);
        if (pedido == null || pedido.UsuarioId != usuarioId)
        {
            throw new KeyNotFoundException($"No existe un pedido con id {id}.");
        }

        return pedido;
    }

    public Pedido Cancelar(int id, int usuarioId)
    {
        var pedido = ObtenerDetalle(id, usuarioId);

        if (pedido.Estado != "Pendiente")
        {
            throw new InvalidOperationException("Solo se pueden cancelar pedidos en estado Pendiente.");
        }

        _pedidoRepository.CambiarEstado(id, "Cancelado", true);

        return ObtenerDetalle(id, usuarioId);
    }

    public List<Pedido> ObtenerTodos(string? estado)
    {
        if (string.IsNullOrWhiteSpace(estado))
        {
            return _pedidoRepository.ObtenerTodos(null);
        }

        var estadoNormalizado = Normalizar(estado, Estados)
            ?? throw new ArgumentException("El estado no es válido.");

        return _pedidoRepository.ObtenerTodos(estadoNormalizado);
    }

    public Pedido ObtenerPorId(int id)
    {
        return _pedidoRepository.ObtenerPorId(id)
            ?? throw new KeyNotFoundException($"No existe un pedido con id {id}.");
    }

    public Pedido CambiarEstado(int id, string nuevoEstado)
    {
        var estado = Normalizar(nuevoEstado, Estados)
            ?? throw new ArgumentException("El estado debe ser Pendiente, Pagado, Enviado, Entregado o Cancelado.");

        var pedido = ObtenerPorId(id);

        if (!Transiciones.TryGetValue(pedido.Estado, out var permitidos) || !permitidos.Contains(estado))
        {
            throw new InvalidOperationException($"No se puede cambiar un pedido de {pedido.Estado} a {estado}.");
        }

        _pedidoRepository.CambiarEstado(id, estado, estado == "Cancelado");

        return ObtenerPorId(id);
    }

    private static string? Normalizar(string? valor, string[] permitidos)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        return permitidos.FirstOrDefault(p => string.Equals(p, valor.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static string FormatearDireccion(Direccion direccion)
    {
        var texto = $"{direccion.Calle} {direccion.Numero}, {direccion.Colonia}, {direccion.Ciudad}, {direccion.Estado}, C.P. {direccion.CodigoPostal}";
        return string.IsNullOrWhiteSpace(direccion.Referencias) ? texto : $"{texto}. Referencias: {direccion.Referencias}";
    }
}
