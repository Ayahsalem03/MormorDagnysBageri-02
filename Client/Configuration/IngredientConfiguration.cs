using Client.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Client.Configuration;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(i => i.IngredientId)
            .HasColumnName("id");

        builder.Property(i => i.Name)
            .HasColumnName("ingredientname")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(i => i.ArticleNumber)
            .HasColumnName("articlenumber")
            .HasMaxLength(15);

        builder.Property(i => i.PricePerKg)
            .HasColumnName("priceperkg")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.SupplierId)
            .HasColumnName("supplier_id");

        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.Ingredients)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}