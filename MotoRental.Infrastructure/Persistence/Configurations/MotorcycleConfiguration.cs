using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Infrastructure.Persistence.Configurations;

public class MotorcycleConfiguration : IEntityTypeConfiguration<Motorcycle>
{
    public void Configure(EntityTypeBuilder<Motorcycle> builder)
    {
        builder.ToTable("motorcycles");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id").HasMaxLength(100);
        builder.Property(m => m.Year).HasColumnName("year").IsRequired();
        builder.Property(m => m.Model).HasColumnName("model").HasMaxLength(200).IsRequired();
        builder.Property(m => m.LicensePlate).HasColumnName("license_plate").HasMaxLength(20).IsRequired();
        builder.Property(m => m.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(m => m.LicensePlate).IsUnique();

        builder.Ignore(m => m.DomainEvents);
    }
}