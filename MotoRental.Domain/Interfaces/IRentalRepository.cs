using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces;

public interface IRentalRepository
{
    Task<Rental?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<bool> ExistsByMotorcycleIdAsync(string motorcycleId, CancellationToken ct = default);
    Task AddAsync(Rental rental, CancellationToken ct = default);
    Task UpdateAsync(Rental rental, CancellationToken ct = default);
}