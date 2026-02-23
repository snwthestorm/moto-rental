using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces;

public interface IMotorcycle2024NotificationRepository
{
    Task AddAsync(Motorcycle2024Notification notification, CancellationToken ct = default);
    Task<IEnumerable<Motorcycle2024Notification>> GetAllAsync(CancellationToken ct = default);
}