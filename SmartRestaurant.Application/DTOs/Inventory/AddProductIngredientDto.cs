using System.ComponentModel.DataAnnotations;

namespace SmartRestaurant.Application.DTOs.Inventory;

// Formulario para agregar un insumo a la receta de un producto
public class AddProductIngredientDto
{
    [Display(Name = "Producto")]
    public int ProductId { get; set; }

    [Display(Name = "Insumo")]
    public int InventoryItemId { get; set; }

    [Display(Name = "Cantidad por unidad")]
    public decimal Quantity { get; set; }
}
