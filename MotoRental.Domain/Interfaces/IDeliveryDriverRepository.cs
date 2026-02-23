using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces;

public interface IDeliveryDriverRepository
{
    Task<DeliveryDriver?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken ct = default);
    Task<bool> ExistsByCnhNumberAsync(string cnhNumber, CancellationToken ct = default);
    Task AddAsync(DeliveryDriver driver, CancellationToken ct = default);
    Task UpdateAsync(DeliveryDriver driver, CancellationToken ct = default);
}