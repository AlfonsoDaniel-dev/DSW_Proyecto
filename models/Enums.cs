namespace DSW_Proyecto.models;

public enum Rol
{
    Cliente,
    Administrador
}

public enum EstadoPedido
{
    Pendiente,
    Pagado,
    Enviado,
    Entregado,
    Cancelado
}

public enum MetodoPago
{
    Tarjeta,
    Transferencia,
    ContraEntrega
}
