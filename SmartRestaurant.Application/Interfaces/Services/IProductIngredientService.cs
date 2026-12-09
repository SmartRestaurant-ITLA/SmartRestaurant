using SmartRestaurant.Application.DTOs.Inventory;

namespace SmartRestaurant.Application.Interfaces.Services;

public interface IProductIngredientService
{
    Task<IReadOnlyList<ProductIngredientDto>> GetByProductAsync(int productId, CancellationToken ct = default);   // ver la receta

    Task<int> AddAsync(AddProductIngredientDto dto, CancellationToken ct = default);                               // agregar insumo

    Task<bool> UpdateQuantityAsync(int id, decimal quantity, CancellationToken ct = default);                      // cambiar cantidad

    Task<bool> RemoveAsync(int id, CancellationToken ct = default);                                                // quitar insumo
}
