using Microsoft.EntityFrameworkCore;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Infrastructure.Persistence.Repositories;

public class RentalRepository : IRentalRepository
{
    private readonly ApplicationDbContext _context;

    public RentalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Rental?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Rentals.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<bool> ExistsByMotorcycleIdAsync(string motorcycleId, CancellationToken cancellationToken = default)
    {
        return await _context.Rentals.AnyAsync(r => r.MotorcycleId == motorcycleId, cancellationToken);
    }

    public async Task AddAsync(Rental rental, CancellationToken cancellationToken = default)
    {
        await _context.Rentals.AddAsync(rental, cancellationToken);
    }

    public Task UpdateAsync(Rental rental, CancellationToken cancellationToken = default)
    {
        _context.Rentals.Update(rental);
        return Task.CompletedTask;
    }
}
