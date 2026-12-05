namespace gxs_orders.Api.Domain.Entities.Orders;

public enum OrderStatus
{
    Recibida = 0,
    EnRevision = 1,
    Aprobada = 2,
    EnProduccion = 3,
    Enviada = 4,
    Entregada = 5,
    Rechazada = 6
}
