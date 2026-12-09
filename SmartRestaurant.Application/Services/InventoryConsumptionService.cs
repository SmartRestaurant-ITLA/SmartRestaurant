using FluentValidation;
using FluentValidation.Results;
using SmartRestaurant.Application.Interfaces.Repositories;
using SmartRestaurant.Application.Interfaces.Services;
using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Application.Services;

// Descuenta o devuelve insumos según la receta de los productos de un pedido.
// Los productos sin receta no afectan el inventario.
public class InventoryConsumptionService : IInventoryConsumptionService
{
    private readonly IProductIngredientRepository _ingredientRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IInventoryMovementRepository _movementRepository;

    public InventoryConsumptionService(
        IProductIngredientRepository ingredientRepository,
        IInventoryItemRepository itemRepository,
        IInventoryMovementRepository movementRepository)
    {
        _ingredientRepository = ingredientRepository;
        _itemRepository = itemRepository;
        _movementRepository = movementRepository;
    }

    // DESCONTAR (pedido pasa a "En preparación")
    public async Task ConsumeForOrderAsync(int orderId, IReadOnlyCollection<OrderDetail> details, CancellationToken ct = default)
    {
        var required = await CalculateRequiredAsync(details, ct);
        if (required.Count == 0)
            return;   // ningún producto del pedido tiene receta

        var items = await LoadItemsAsync(required.Keys, ct);

        // 1. Revisar TODO antes de descontar: si un insumo no alcanza, no se descuenta ninguno
        var failures = new List<ValidationFailure>();
        foreach (var (itemId, quantity) in required)
        {
            var item = items[itemId];

            if (!item.IsActive)
                failures.Add(new ValidationFailure("Inventory", $"El insumo '{item.Name}' está inactivo."));
            else if (item.CurrentStock < quantity)
                failures.Add(new ValidationFailure("Inventory",
                    $"No hay suficiente stock de '{item.Name}': se necesitan {quantity:0.###} y hay {item.CurrentStock:0.###}."));
        }

        if (failures.Count > 0)
            throw new ValidationException(failures);

        // 2. Registrar una salida por insumo (el dominio baja el stock y crea el movimiento)
        var movements = required
            .Select(r => items[r.Key].RegisterExit(r.Value, DateTime.Now, $"Pedido #{orderId}", "Descuento automático al pasar a preparación"))
            .ToList();

        // 3. Guardar todo junto
        await _movementRepository.RegisterManyAsync(items.Values.ToList(), movements, ct);
    }

    // DEVOLVER (pedido cancelado después de estar en preparación)
    public async Task ReturnForOrderAsync(int orderId, IReadOnlyCollection<OrderDetail> details, CancellationToken ct = default)
    {
        var required = await CalculateRequiredAsync(details, ct);
        if (required.Count == 0)
            return;

        var items = await LoadItemsAsync(required.Keys, ct);

        // Los insumos inactivos no admiten movimientos; se devuelven solo los activos
        var movements = required
            .Where(r => items[r.Key].IsActive)
            .Select(r => items[r.Key].RegisterEntry(r.Value, DateTime.Now, $"Pedido #{orderId}", "Devolución por cancelación del pedido"))
            .ToList();

        if (movements.Count > 0)
            await _movementRepository.RegisterManyAsync(items.Values.ToList(), movements, ct);
    }

    // Suma cuánto de cada insumo necesita el pedido: cantidad de la receta × cantidad pedida
    private async Task<Dictionary<int, decimal>> CalculateRequiredAsync(IReadOnlyCollection<OrderDetail> details, CancellationToken ct)
    {
        var productIds = details.Select(d => d.ProductId).Distinct().ToList();
        var ingredients = await _ingredientRepository.GetByProductIdsAsync(productIds, ct);

        return details
            .Join(ingredients, d => d.ProductId, i => i.ProductId, (d, i) => new { i.InventoryItemId, Amount = i.RequiredFor(d.Quantity) })
            .GroupBy(x => x.InventoryItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
    }

    private async Task<Dictionary<int, InventoryItem>> LoadItemsAsync(IEnumerable<int> itemIds, CancellationToken ct)
    {
        var items = new Dictionary<int, InventoryItem>();
        foreach (var id in itemIds)
        {
            // Restrict en la base impide borrar un insumo usado en una receta, así que siempre existe
            var item = await _itemRepository.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException($"El insumo #{id} de la receta no existe.");
            items[id] = item;
        }
        return items;
    }
}
