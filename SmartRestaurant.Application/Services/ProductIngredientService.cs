using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using SmartRestaurant.Application.DTOs.Inventory;
using SmartRestaurant.Application.Interfaces.Repositories;
using SmartRestaurant.Application.Interfaces.Services;
using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Application.Services;

// Administra la receta de cada producto (qué insumos usa y cuánto).
public class ProductIngredientService : IProductIngredientService
{
    private readonly IProductIngredientRepository _repository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryItemRepository _itemRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<AddProductIngredientDto> _addValidator;

    public ProductIngredientService(
        IProductIngredientRepository repository,
        IProductRepository productRepository,
        IInventoryItemRepository itemRepository,
        IMapper mapper,
        IValidator<AddProductIngredientDto> addValidator)
    {
        _repository = repository;
        _productRepository = productRepository;
        _itemRepository = itemRepository;
        _mapper = mapper;
        _addValidator = addValidator;
    }

    // VER LA RECETA DE UN PRODUCTO
    public async Task<IReadOnlyList<ProductIngredientDto>> GetByProductAsync(int productId, CancellationToken ct = default)
    {
        var ingredients = await _repository.GetByProductAsync(productId, ct);
        return _mapper.Map<List<ProductIngredientDto>>(ingredients);
    }

    // AGREGAR UN INSUMO A LA RECETA
    public async Task<int> AddAsync(AddProductIngredientDto dto, CancellationToken ct = default)
    {
        // 1. Validar el formulario
        await _addValidator.ValidateAndThrowAsync(dto, ct);

        // 2. El producto y el insumo deben existir; el insumo debe estar activo
        if (await _productRepository.GetByIdAsync(dto.ProductId, ct) is null)
            throw Failure(nameof(AddProductIngredientDto.ProductId), "El producto seleccionado no existe.");

        var item = await _itemRepository.GetByIdAsync(dto.InventoryItemId, ct);
        if (item is null)
            throw Failure(nameof(AddProductIngredientDto.InventoryItemId), "El insumo seleccionado no existe.");

        if (!item.IsActive)
            throw Failure(nameof(AddProductIngredientDto.InventoryItemId), $"El insumo '{item.Name}' está inactivo.");

        // 3. No repetir el mismo insumo en la receta (para cambiarlo se edita la cantidad)
        if (await _repository.ExistsAsync(dto.ProductId, dto.InventoryItemId, ct))
            throw Failure(nameof(AddProductIngredientDto.InventoryItemId), $"'{item.Name}' ya está en la receta. Cambia su cantidad en la lista.");

        // 4. Guardar
        var ingredient = new ProductIngredient(dto.ProductId, dto.InventoryItemId, dto.Quantity);
        await _repository.AddAsync(ingredient, ct);
        return ingredient.Id;
    }

    // CAMBIAR LA CANTIDAD DE UN INSUMO
    // Si la cantidad no es válida, el dominio lanza DomainException.
    public async Task<bool> UpdateQuantityAsync(int id, decimal quantity, CancellationToken ct = default)
    {
        var ingredient = await _repository.GetByIdAsync(id, ct);
        if (ingredient is null)
            return false;

        ingredient.UpdateQuantity(quantity);
        await _repository.UpdateAsync(ingredient, ct);
        return true;
    }

    // QUITAR UN INSUMO DE LA RECETA
    public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
    {
        var ingredient = await _repository.GetByIdAsync(id, ct);
        if (ingredient is null)
            return false;

        await _repository.DeleteAsync(ingredient, ct);
        return true;
    }

    private static ValidationException Failure(string property, string message) =>
        new(new[] { new ValidationFailure(property, message) });
}
