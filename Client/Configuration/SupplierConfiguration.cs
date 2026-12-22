using Client.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Client.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(s => s.SupplierId)
            .HasColumnName("id");

        builder.Property(s => s.Name)
            .HasColumnName("suppliername")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(s => s.ContactPerson)
            .HasColumnName("contactperson")
            .HasMaxLength(80);

        builder.Property(s => s.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20);

        builder.Property(s => s.Email)
            .HasColumnName("email")
            .HasMaxLength(128);

        builder.Property(s => s.AddressId)
            .HasColumnName("address_id");

        builder.HasOne(s => s.Address)
            .WithMany(a => a.Suppliers)
            .HasForeignKey(s => s.AddressId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}