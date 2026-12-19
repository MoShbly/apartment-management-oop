using ApartmentManagement.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>"Apartments" tablosu eşlemesi.</summary>
public class ApartmentConfiguration : IEntityTypeConfiguration<Apartment>
{
    public void Configure(EntityTypeBuilder<Apartment> builder)
    {
        builder.ToTable("Apartments");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.ApartmentNumber)
            .IsRequired()
            .HasMaxLength(Apartment.MaxNumberLength);

        // Aynı daire numarası iki kez kaydedilemez.
        builder.HasIndex(a => a.ApartmentNumber).IsUnique();

        builder.Property(a => a.Floor).IsRequired();

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);

        builder.Property(a => a.CreatedAt).IsRequired();

        // Residents salt-okunur bir koleksiyondur; EF Core private "_residents" alanını doğrudan kullanır.
        builder.Navigation(a => a.Residents)
            .HasField("_residents")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}