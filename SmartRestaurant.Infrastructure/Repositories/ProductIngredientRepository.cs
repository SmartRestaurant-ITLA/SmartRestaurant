using Microsoft.EntityFrameworkCore;
using SmartRestaurant.Application.Interfaces.Repositories;
using SmartRestaurant.Domain.Entities;
using SmartRestaurant.Infrastructure.Contexts;

namespace SmartRestaurant.Infrastructure.Repositories;

public class ProductIngredientRepository : IProductIngredientRepository
{
    private readonly SmartRestaurantDbContext _context;
    private readonly DbSet<ProductIngredient> _ingredients;

    public ProductIngredientRepository(SmartRestaurantDbContext context)
    {
        _context = context;
        _ingredients = context.Set<ProductIngredient>();   // la tabla de recetas, sin tocar el DbContext
    }

    // RECETA DE UN PRODUCTO (con los datos del insumo para mostrarlos)
    public async Task<IReadOnlyList<ProductIngredient>> GetByProductAsync(int productId, CancellationToken ct = default)
    {
        return await _ingredients
            .AsNoTracking()
            .Include(pi => pi.InventoryItem)
            .Where(pi => pi.ProductId == productId)
            .OrderBy(pi => pi.InventoryItem!.Name)
            .ToListAsync(ct);
    }

    // RECETAS DE VARIOS PRODUCTOS (por ejemplo, todos los de un pedido)
    public async Task<IReadOnlyList<ProductIngredient>> GetByProductIdsAsync(IReadOnlyCollection<int> productIds, CancellationToken ct = default)
    {
        return await _ingredients
            .AsNoTracking()
            .Where(pi => productIds.Contains(pi.ProductId))
            .ToListAsync(ct);
    }

    // BUSCAR UNO POR ID
    public async Task<ProductIngredient?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _ingredients.FirstOrDefaultAsync(pi => pi.Id == id, ct);
    }

    // ¿ESE INSUMO YA ESTÁ EN LA RECETA DEL PRODUCTO?
    public async Task<bool> ExistsAsync(int productId, int inventoryItemId, CancellationToken ct = default)
    {
        return await _ingredients.AnyAsync(pi => pi.ProductId == productId && pi.InventoryItemId == inventoryItemId, ct);
    }

    // GUARDAR NUEVO
    public async Task AddAsync(ProductIngredient ingredient, CancellationToken ct = default)
    {
        _ingredients.Add(ingredient);
        await _context.SaveChangesAsync(ct);
    }

    // GUARDAR CAMBIOS
    public async Task UpdateAsync(ProductIngredient ingredient, CancellationToken ct = default)
    {
        _ingredients.Update(ingredient);
        await _context.SaveChangesAsync(ct);
    }

    // BORRAR
    public async Task DeleteAsync(ProductIngredient ingredient, CancellationToken ct = default)
    {
        _ingredients.Remove(ingredient);
        await _context.SaveChangesAsync(ct);
    }
}
