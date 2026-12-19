using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Infrastructure.Persistence.Converters;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>
/// Kalıtım eşlemesi (TPH - Table Per Hierarchy): soyut <see cref="Person"/> ve alt sınıfları
/// tek bir "People" tablosunda tutulur. "PersonType" sütunu satırın hangi sınıfa ait olduğunu belirtir.
/// </summary>
public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public const string TableName = "People";
    public const string DiscriminatorColumn = "PersonType";
    public const string ResidentDiscriminator = "Resident";
    public const string BuildingManagerDiscriminator = "BuildingManager";

    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable(TableName);
        builder.HasKey(p => p.Id);

        builder.HasDiscriminator<string>(DiscriminatorColumn)
            .HasValue<Resident>(ResidentDiscriminator)
            .HasValue<BuildingManager>(BuildingManagerDiscriminator);

        builder.Property<string>(DiscriminatorColumn).HasMaxLength(30);

        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(ConfigurationConstants.PersonNameMaxLength);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(ConfigurationConstants.PersonNameMaxLength);

        // Değer nesnesi metne dönüştürülerek saklanır.
        builder.Property(p => p.PhoneNumber)
            .IsRequired()
            .HasConversion(new PhoneNumberConverter())
            .HasMaxLength(ConfigurationConstants.PhoneMaxLength);

        builder.Property(p => p.Email).HasMaxLength(ConfigurationConstants.EmailMaxLength);

        builder.Property(p => p.CreatedAt).IsRequired();

        // Hesaplanan özellik; veritabanında sütunu yoktur.
        builder.Ignore(p => p.FullName);

        builder.HasIndex(p => new { p.LastName, p.FirstName });
    }
}