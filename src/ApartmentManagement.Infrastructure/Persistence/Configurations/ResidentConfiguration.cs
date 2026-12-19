using ApartmentManagement.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>Sakine özgü eşleme: her sakin bir daireye bağlıdır (Apartment 1 - N Resident).</summary>
public class ResidentConfiguration : IEntityTypeConfiguration<Resident>
{
    public void Configure(EntityTypeBuilder<Resident> builder)
    {
        // Restrict: sakini olan daire silinemez (veritabanı da engeller).
        builder.HasOne(r => r.Apartment)
            .WithMany(a => a.Residents)
            .HasForeignKey(r => r.ApartmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}