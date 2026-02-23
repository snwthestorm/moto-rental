using Microsoft.EntityFrameworkCore;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Infrastructure.Persistence.Repositories;

public class DeliveryDriverRepository : IDeliveryDriverRepository
{
    private readonly ApplicationDbContext _context;

    public DeliveryDriverRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DeliveryDriver?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.DeliveryDrivers.FindAsync([id], cancellationToken);
    }

    public async Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken cancellationToken = default)
    {
        return await _context.DeliveryDrivers.AnyAsync(d => d.Cnpj == cnpj, cancellationToken);
    }

    public async Task<bool> ExistsByCnhNumberAsync(string cnhNumber, CancellationToken cancellationToken = default)
    {
        return await _context.DeliveryDrivers.AnyAsync(d => d.CnhNumber == cnhNumber, cancellationToken);
    }

    public async Task AddAsync(DeliveryDriver driver, CancellationToken cancellationToken = default)
    {
        await _context.DeliveryDrivers.AddAsync(driver, cancellationToken);
    }

    public Task UpdateAsync(DeliveryDriver driver, CancellationToken cancellationToken = default)
    {
        _context.DeliveryDrivers.Update(driver);
        return Task.CompletedTask;
    }
}