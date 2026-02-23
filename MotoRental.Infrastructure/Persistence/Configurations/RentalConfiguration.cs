using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Infrastructure.Persistence.Configurations;

public class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.ToTable("rentals");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id").HasMaxLength(100);
        builder.Property(r => r.DailyRate).HasColumnName("daily_rate").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(r => r.DeliveryDriverId).HasColumnName("delivery_driver_id").HasMaxLength(100).IsRequired();
        builder.Property(r => r.MotorcycleId).HasColumnName("motorcycle_id").HasMaxLength(100).IsRequired();
        builder.Property(r => r.StartDate).HasColumnName("start_date").IsRequired();
        builder.Property(r => r.EndDate).HasColumnName("end_date").IsRequired();
        builder.Property(r => r.ExpectedEndDate).HasColumnName("expected_end_date").IsRequired();
        builder.Property(r => r.ReturnDate).HasColumnName("return_date");
        builder.Property(r => r.Plan).HasColumnName("plan").IsRequired();
        builder.Property(r => r.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasOne(r => r.DeliveryDriver)
            .WithMany()
            .HasForeignKey(r => r.DeliveryDriverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Motorcycle)
            .WithMany()
            .HasForeignKey(r => r.MotorcycleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => r.MotorcycleId);
        builder.HasIndex(r => r.DeliveryDriverId);

        builder.Ignore(r => r.DomainEvents);
    }
}