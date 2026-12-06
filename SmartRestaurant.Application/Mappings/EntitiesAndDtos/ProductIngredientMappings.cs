using AutoMapper;
using SmartRestaurant.Application.DTOs.Inventory;
using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Application.Mappings.EntitiesAndDtos;

public class ProductIngredientMappingProfile : Profile
{
    public ProductIngredientMappingProfile()
    {
        // Entidad → DTO para mostrar la receta.
        // Los datos del insumo vienen de la navegación InventoryItem.
        CreateMap<ProductIngredient, ProductIngredientDto>()
            .ForMember(dest => dest.InventoryItemName, opt => opt.MapFrom(src => src.InventoryItem!.Name))
            .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.InventoryItem!.Unit))
            .ForMember(dest => dest.CurrentStock, opt => opt.MapFrom(src => src.InventoryItem!.CurrentStock))
            .ForMember(dest => dest.IsInventoryItemActive, opt => opt.MapFrom(src => src.InventoryItem!.IsActive));
    }
}
