using Microsoft.EntityFrameworkCore;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Infrastructure.Persistence.Repositories;

public class MotorcycleRepository : IMotorcycleRepository
{
    private readonly ApplicationDbContext _context;

    public MotorcycleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Motorcycle?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Motorcycles.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Motorcycle>> GetAllAsync(string? licensePlate = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Motorcycles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(licensePlate))
        {
            query = query.Where(m => m.LicensePlate == licensePlate);
        }

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByLicensePlateAsync(string licensePlate, CancellationToken cancellationToken = default)
    {
        return await _context.Motorcycles.AnyAsync(m => m.LicensePlate == licensePlate, cancellationToken);
    }

    public async Task AddAsync(Motorcycle motorcycle, CancellationToken cancellationToken = default)
    {
        await _context.Motorcycles.AddAsync(motorcycle, cancellationToken);
    }

    public Task UpdateAsync(Motorcycle motorcycle, CancellationToken cancellationToken = default)
    {
        _context.Motorcycles.Update(motorcycle);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Motorcycle motorcycle, CancellationToken cancellationToken = default)
    {
        _context.Motorcycles.Remove(motorcycle);
        return Task.CompletedTask;
    }
}