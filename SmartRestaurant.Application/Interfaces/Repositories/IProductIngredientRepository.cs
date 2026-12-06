using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Application.Interfaces.Repositories;

public interface IProductIngredientRepository
{
    Task<IReadOnlyList<ProductIngredient>> GetByProductAsync(int productId, CancellationToken ct = default);          // receta de un producto

    Task<IReadOnlyList<ProductIngredient>> GetByProductIdsAsync(IReadOnlyCollection<int> productIds, CancellationToken ct = default);  // recetas de varios productos (un pedido)

    Task<ProductIngredient?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<bool> ExistsAsync(int productId, int inventoryItemId, CancellationToken ct = default);                      // ¿ese insumo ya está en la receta?

    Task AddAsync(ProductIngredient ingredient, CancellationToken ct = default);

    Task UpdateAsync(ProductIngredient ingredient, CancellationToken ct = default);

    Task DeleteAsync(ProductIngredient ingredient, CancellationToken ct = default);
}
