using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;

namespace MotoRental.Infrastructure.Persistence.Configurations;

public class DeliveryDriverConfiguration : IEntityTypeConfiguration<DeliveryDriver>
{
    public void Configure(EntityTypeBuilder<DeliveryDriver> builder)
    {
        builder.ToTable("delivery_drivers");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").HasMaxLength(100);
        builder.Property(d => d.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(d => d.Cnpj).HasColumnName("cnpj").HasMaxLength(14).IsRequired();
        builder.Property(d => d.BirthDate).HasColumnName("birth_date").IsRequired();
        builder.Property(d => d.CnhNumber).HasColumnName("cnh_number").HasMaxLength(20).IsRequired();
        builder.Property(d => d.CnhType).HasColumnName("cnh_type")
            .HasConversion(
                v => v.ToString(),
                v => (CnhType)Enum.Parse(typeof(CnhType), v))
            .HasMaxLength(10)
            .IsRequired();
        builder.Property(d => d.CnhImagePath).HasColumnName("cnh_image_path").HasMaxLength(500);
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasIndex(d => d.Cnpj).IsUnique();
        builder.HasIndex(d => d.CnhNumber).IsUnique();
    }
}