using SmartRestaurant.Domain.Enums;

namespace SmartRestaurant.Application.DTOs.Inventory;

// Un insumo de la receta de un producto, listo para mostrar
public class ProductIngredientDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int InventoryItemId { get; set; }

    public string InventoryItemName { get; set; } = string.Empty;

    public UnitOfMeasure Unit { get; set; }

    // Cantidad del insumo por cada unidad del producto
    public decimal Quantity { get; set; }

    // Stock actual del insumo (para ver si alcanza)
    public decimal CurrentStock { get; set; }

    public bool IsInventoryItemActive { get; set; }
}
