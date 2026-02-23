namespace MotoRental.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMotorcycleRepository Motorcycles { get; }
    IDeliveryDriverRepository DeliveryDrivers { get; }
    IRentalRepository Rentals { get; }
    IMotorcycle2024NotificationRepository Motorcycle2024Notifications { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}