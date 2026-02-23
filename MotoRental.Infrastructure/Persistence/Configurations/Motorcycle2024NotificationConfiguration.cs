using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Infrastructure.Persistence.Configurations;

public class Motorcycle2024NotificationConfiguration : IEntityTypeConfiguration<Motorcycle2024Notification>
{
    public void Configure(EntityTypeBuilder<Motorcycle2024Notification> builder)
    {
        builder.ToTable("motorcycle_2024_notifications");

        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).HasColumnName("id").HasMaxLength(100);
        builder.Property(n => n.MotorcycleId).HasColumnName("motorcycle_id").HasMaxLength(100).IsRequired();
        builder.Property(n => n.Year).HasColumnName("year").IsRequired();
        builder.Property(n => n.Model).HasColumnName("model").HasMaxLength(200).IsRequired();
        builder.Property(n => n.LicensePlate).HasColumnName("license_plate").HasMaxLength(20).IsRequired();
        builder.Property(n => n.NotifiedAt).HasColumnName("notified_at").IsRequired();

        builder.Ignore(n => n.DomainEvents);
    }
}