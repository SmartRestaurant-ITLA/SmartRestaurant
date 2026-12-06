using FluentValidation;
using SmartRestaurant.Application.DTOs.Inventory;

namespace SmartRestaurant.Application.Validators.Inventory;

// Valida el formulario de "agregar insumo a un producto".
// Que el producto y el insumo existan lo revisa el servicio (necesita la base de datos).
public class AddProductIngredientDtoValidator : AbstractValidator<AddProductIngredientDto>
{
    public AddProductIngredientDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Selecciona un producto válido.");

        RuleFor(x => x.InventoryItemId)
            .GreaterThan(0).WithMessage("Selecciona un insumo válido.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.")
            .PrecisionScale(18, 3, true).WithMessage("La cantidad admite como máximo 3 decimales.");
    }
}
