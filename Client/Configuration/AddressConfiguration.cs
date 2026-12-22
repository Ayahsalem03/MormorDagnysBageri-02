using Client.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Client.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.Property(a => a.AddressId)
            .HasColumnName("id");

        builder.Property(a => a.Street)
            .HasColumnName("street")
            .HasMaxLength(100);

        builder.Property(a => a.PostalCode)
            .HasColumnName("postalcode")
            .HasMaxLength(10);

        builder.Property(a => a.City)
            .HasColumnName("city")
            .HasMaxLength(50)
            .IsRequired();
    }
}