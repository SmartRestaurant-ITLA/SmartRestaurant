using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Infrastructure.Configurations;

public class ProductIngredientConfigurations : IEntityTypeConfiguration<ProductIngredient>
{
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.ToTable("ProductIngredients");

        builder.HasKey(pi => pi.Id);

        // Relación con el producto, sin agregar nada a la entidad Product.
        // Cascade: si un producto se borra, su receta se borra con él.
        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relación con el insumo.
        // Restrict: no se puede borrar un insumo que esté en alguna receta (los insumos se desactivan).
        builder.HasOne(pi => pi.InventoryItem)
            .WithMany()
            .HasForeignKey(pi => pi.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(pi => pi.Quantity).HasPrecision(18, 3);

        builder.Property(pi => pi.CreatedAt).IsRequired();

        // Un mismo insumo no se repite en la receta de un producto
        builder.HasIndex(pi => new { pi.ProductId, pi.InventoryItemId }).IsUnique();
    }
}
