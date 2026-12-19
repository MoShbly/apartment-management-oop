using ApartmentManagement.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>Bina yöneticisine özgü sütunlar ("People" tablosunda, yalnızca yönetici satırlarında dolu).</summary>
public class BuildingManagerConfiguration : IEntityTypeConfiguration<BuildingManager>
{
    public void Configure(EntityTypeBuilder<BuildingManager> builder)
    {
        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.CompanyName).HasMaxLength(150);
    }
}