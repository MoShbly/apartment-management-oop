using ApartmentManagement.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>"MaintenanceRequests" tablosu eşlemesi.</summary>
public class MaintenanceRequestConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.ToTable("MaintenanceRequests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Title).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Description).IsRequired().HasMaxLength(1000);

        // Enum'lar veritabanında okunabilir metin olarak saklanır ("Elevator", "High", "Pending").
        builder.Property(r => r.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);

        builder.Property(r => r.Priority)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);

        builder.Property(r => r.AiSuggestedCategory)
            .HasConversion<string>()
            .HasMaxLength(ConfigurationConstants.EnumMaxLength);

        builder.Property(r => r.AiConfidence);
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.UpdatedAt);

        // Hesaplanan özellikler; veritabanında sütunları yoktur.
        builder.Ignore(r => r.IsAiSuggestionOverridden);
        builder.Ignore(r => r.IsOpen);

        // Restrict: talebi olan sakin veya daire silinemez.
        builder.HasOne(r => r.Resident)
            .WithMany()
            .HasForeignKey(r => r.ResidentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Apartment)
            .WithMany()
            .HasForeignKey(r => r.ApartmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // Filtreleme ve raporlama sorguları için indeksler.
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.Category);
        builder.HasIndex(r => r.Priority);
    }
}