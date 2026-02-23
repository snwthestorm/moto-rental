using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces;

public interface IMotorcycleRepository
{
    Task<Motorcycle?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IEnumerable<Motorcycle>> GetAllAsync(string? licensePlate = null, CancellationToken ct = default);
    Task<bool> ExistsByLicensePlateAsync(string licensePlate, CancellationToken ct = default);
    Task AddAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task UpdateAsync(Motorcycle motorcycle, CancellationToken ct = default);
    Task DeleteAsync(Motorcycle motorcycle, CancellationToken ct = default);
}