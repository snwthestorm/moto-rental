using Microsoft.EntityFrameworkCore;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Infrastructure.Persistence.Repositories;

public class Motorcycle2024NotificationRepository : IMotorcycle2024NotificationRepository
{
    private readonly ApplicationDbContext _context;

    public Motorcycle2024NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Motorcycle2024Notification notification, CancellationToken cancellationToken = default)
    {
        await _context.Motorcycle2024Notifications.AddAsync(notification, cancellationToken);
    }

    public async Task<IEnumerable<Motorcycle2024Notification>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Motorcycle2024Notifications.AsNoTracking().ToListAsync(cancellationToken);
    }
}
