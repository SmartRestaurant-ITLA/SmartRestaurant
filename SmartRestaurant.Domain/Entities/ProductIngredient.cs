using SmartRestaurant.Domain.Common;
using SmartRestaurant.Domain.Exceptions;

namespace SmartRestaurant.Domain.Entities;

// Receta de un producto: qué insumo usa y cuánto por cada unidad vendida.
// Ejemplo: "Hamburguesa" usa 0.200 kg de "Carne molida".
// Es una entidad del módulo de inventario: no modifica la entidad Product.
public class ProductIngredient : BaseEntity
{
    // ---------- Datos ----------

    public int ProductId { get; private set; }

    public int InventoryItemId { get; private set; }

    public InventoryItem? InventoryItem { get; private set; }

    // Cantidad del insumo (en su unidad de medida) por cada unidad del producto
    public decimal Quantity { get; private set; }

    // ---------- Constructores ----------

    // Constructor vacío que EF Core usa para leer los datos de la base
    private ProductIngredient()
    {
    }

    public ProductIngredient(int productId, int inventoryItemId, decimal quantity)
    {
        if (productId <= 0)
            throw new DomainException("El producto no es válido.");

        if (inventoryItemId <= 0)
            throw new DomainException("El insumo no es válido.");

        EnsureValidQuantity(quantity);

        ProductId = productId;
        InventoryItemId = inventoryItemId;
        Quantity = quantity;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    // ---------- Comportamiento ----------

    public void UpdateQuantity(decimal quantity)
    {
        EnsureValidQuantity(quantity);
        Quantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    // Cuánto insumo se necesita para preparar cierta cantidad del producto
    public decimal RequiredFor(int productQuantity) => Quantity * productQuantity;

    private static void EnsureValidQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new DomainException("La cantidad del insumo debe ser mayor que cero.");
    }
}
