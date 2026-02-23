using MotoRental.Domain.Interfaces;
using MotoRental.Infrastructure.Persistence.Repositories;

namespace MotoRental.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IMotorcycleRepository? _motorcycles;
    private IDeliveryDriverRepository? _deliveryDrivers;
    private IRentalRepository? _rentals;
    private IMotorcycle2024NotificationRepository? _motorcycle2024Notifications;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IMotorcycleRepository Motorcycles =>
        _motorcycles ??= new MotorcycleRepository(_context);

    public IDeliveryDriverRepository DeliveryDrivers =>
        _deliveryDrivers ??= new DeliveryDriverRepository(_context);

    public IRentalRepository Rentals =>
        _rentals ??= new RentalRepository(_context);

    public IMotorcycle2024NotificationRepository Motorcycle2024Notifications =>
        _motorcycle2024Notifications ??= new Motorcycle2024NotificationRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
