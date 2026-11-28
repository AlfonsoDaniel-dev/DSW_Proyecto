using DSW_Proyecto.models;

namespace DSW_Proyecto.DTOs;

public static class Mapeo
{
    public static UsuarioDTO ADto(this Usuario usuario)
    {
        return new UsuarioDTO
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellidos = usuario.Apellidos,
            Correo = usuario.Correo,
            Telefono = usuario.Telefono,
            Rol = usuario.Rol,
            FechaRegistro = usuario.FechaRegistro
        };
    }

    public static Usuario AModelo(this RegistroDTO dto)
    {
        return new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Correo = dto.Correo,
            Telefono = dto.Telefono
        };
    }

    public static Usuario AModelo(this ActualizarPerfilDTO dto)
    {
        return new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Correo = dto.Correo,
            Telefono = dto.Telefono
        };
    }

    public static CategoriaDTO ADto(this Categoria categoria)
    {
        return new CategoriaDTO
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activa = categoria.Activa
        };
    }

    public static Categoria AModelo(this CategoriaGuardarDTO dto)
    {
        return new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };
    }

    public static ProductoDTO ADto(this Producto producto)
    {
        return new ProductoDTO
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            ImagenUrl = producto.ImagenUrl,
            Activo = producto.Activo,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = producto.Categoria?.Nombre ?? ""
        };
    }

    public static Producto AModelo(this ProductoGuardarDTO dto)
    {
        return new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl,
            CategoriaId = dto.CategoriaId
        };
    }

    public static DireccionDTO ADto(this Direccion direccion)
    {
        return new DireccionDTO
        {
            Id = direccion.Id,
            Calle = direccion.Calle,
            Numero = direccion.Numero,
            Colonia = direccion.Colonia,
            Ciudad = direccion.Ciudad,
            Estado = direccion.Estado,
            CodigoPostal = direccion.CodigoPostal,
            Referencias = direccion.Referencias,
            EsPredeterminada = direccion.EsPredeterminada
        };
    }

    public static Direccion AModelo(this DireccionGuardarDTO dto)
    {
        return new Direccion
        {
            Calle = dto.Calle,
            Numero = dto.Numero,
            Colonia = dto.Colonia,
            Ciudad = dto.Ciudad,
            Estado = dto.Estado,
            CodigoPostal = dto.CodigoPostal,
            Referencias = dto.Referencias
        };
    }

    public static CarritoItemDTO ADto(this CarritoItem item)
    {
        var precio = item.Producto?.Precio ?? 0;

        return new CarritoItemDTO
        {
            ProductoId = item.ProductoId,
            NombreProducto = item.Producto?.Nombre ?? "",
            ImagenUrl = item.Producto?.ImagenUrl ?? "",
            PrecioUnitario = precio,
            Cantidad = item.Cantidad,
            StockDisponible = item.Producto?.Stock ?? 0,
            Subtotal = precio * item.Cantidad
        };
    }

    public static PedidoDTO ADto(this Pedido pedido)
    {
        return new PedidoDTO
        {
            Id = pedido.Id,
            UsuarioId = pedido.UsuarioId,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado,
            MetodoPago = pedido.MetodoPago,
            DireccionEnvio = pedido.DireccionEnvio,
            Subtotal = pedido.Subtotal,
            CostoEnvio = pedido.CostoEnvio,
            Total = pedido.Total,
            Detalles = pedido.Detalles.Select(d => new PedidoDetalleDTO
            {
                ProductoId = d.ProductoId,
                NombreProducto = d.NombreProducto,
                PrecioUnitario = d.PrecioUnitario,
                Cantidad = d.Cantidad,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
