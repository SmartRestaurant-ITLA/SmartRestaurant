using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Application.Interfaces.Services;

// Conecta los pedidos con el inventario usando la receta de cada producto.
public interface IInventoryConsumptionService
{
    // Descuenta los insumos de un pedido (salidas). Si falta stock de algún insumo,
    // lanza ValidationException y no descuenta nada.
    Task ConsumeForOrderAsync(int orderId, IReadOnlyCollection<OrderDetail> details, CancellationToken ct = default);

    // Devuelve los insumos de un pedido cancelado (entradas).
    Task ReturnForOrderAsync(int orderId, IReadOnlyCollection<OrderDetail> details, CancellationToken ct = default);
}
